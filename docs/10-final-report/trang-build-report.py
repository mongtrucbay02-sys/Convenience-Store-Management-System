#!/usr/bin/env python3
"""Build the #254 Word contribution from its reviewable Markdown and evidence.

Requires python-docx and Pillow. Rendering and visual review are a separate gate;
the generator deliberately never creates or marks a QA result as passed.
"""
from __future__ import annotations
import argparse
import hashlib
import json
import re
from pathlib import Path
from urllib.parse import quote, urlsplit
from datetime import datetime, timezone

from docx import Document
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_CELL_VERTICAL_ALIGNMENT
from docx.oxml import OxmlElement
from docx.oxml.ns import qn
from docx.shared import Inches, Mm, Pt, RGBColor
from docx.opc.constants import RELATIONSHIP_TYPE as RT
from PIL import Image

SOURCE = 'f6fa3c524677673c6f40ab07519a7d0066032b83'
REPOSITORY = 'https://github.com/mongtrucbay02-sys/Convenience-Store-Management-System'
INLINE = re.compile(r'\[([^\]]+)\]\(([^)]+)\)|\*\*(.+?)\*\*|`([^`]+)`|(?<!\*)\*([^*]+)\*(?!\*)')


def sha256(path: Path) -> str:
    return hashlib.sha256(path.read_bytes()).hexdigest()


def set_font(run, size=None, bold=None, italic=None):
    run.font.name = 'Times New Roman'
    run._element.get_or_add_rPr().get_or_add_rFonts().set(qn('w:eastAsia'), 'Times New Roman')
    if size is not None: run.font.size = Pt(size)
    if bold is not None: run.bold = bold
    if italic is not None: run.italic = italic


def configure(doc):
    s=doc.sections[0]
    # A4 and margins follow the project's existing final-report reference.
    s.page_width=Mm(210); s.page_height=Mm(297)
    s.left_margin=Mm(22.93); s.right_margin=Mm(22.93)
    s.top_margin=Mm(21); s.bottom_margin=Mm(20)
    s.header_distance=Mm(8); s.footer_distance=Mm(9)
    for name in ['Normal','Title','Subtitle','Heading 1','Heading 2','Heading 3','Caption','List Bullet','List Number']:
        st=doc.styles[name]
        st.font.name='Times New Roman'; st.font.color.rgb=RGBColor(0,0,0)
        st.element.get_or_add_rPr().get_or_add_rFonts().set(qn('w:eastAsia'),'Times New Roman')
        for c in st.element.xpath('.//w:color'):
            for attr in ['themeColor','themeTint','themeShade']: c.attrib.pop(qn('w:'+attr),None)
    normal=doc.styles['Normal']; normal.font.size=Pt(12)
    normal.paragraph_format.line_spacing=1.12
    normal.paragraph_format.space_after=Pt(6)
    normal.paragraph_format.widow_control=True
    for name,size in [('Title',20),('Heading 1',16),('Heading 2',14),('Heading 3',12.5)]:
        st=doc.styles[name];st.font.size=Pt(size);st.font.bold=True
        st.paragraph_format.space_before=Pt(13 if name!='Title' else 0)
        st.paragraph_format.space_after=Pt(7)
        st.paragraph_format.keep_with_next=True
        st.paragraph_format.keep_together=True
        for node in st.element.xpath('.//w:pBdr'): node.getparent().remove(node)
    doc.styles['Caption'].font.size=Pt(10.5)
    doc.styles['Caption'].font.italic=True
    doc.styles['Caption'].paragraph_format.space_before=Pt(4)
    doc.styles['Caption'].paragraph_format.space_after=Pt(9)
    footer=s.footer.paragraphs[0];footer.alignment=WD_ALIGN_PARAGRAPH.CENTER
    r=footer.add_run();set_font(r,10)
    field=OxmlElement('w:fldSimple');field.set(qn('w:instr'),'PAGE');r._r.addnext(field)
    cp=doc.core_properties
    cp.title='Báo cáo khảo sát và thiết kế giao diện Smart Mart'
    cp.subject='Đóng góp issue 254 và bằng chứng giao diện PR 309'
    cp.author='Nhóm 7'
    cp.keywords='Smart Mart, issue 254, PR 309, khảo sát, giao diện'
    cp.comments=''


class Builder:
    def __init__(self, markdown, evidence, document_ref):
        self.markdown=markdown.resolve();self.root=markdown.resolve().parents[2]
        self.evidence=evidence; self.document_ref=document_ref
        self.doc=Document(); configure(self.doc)
        self.images=[];self.links=[]

    def link_target(self, target):
        if target.startswith(('https://','http://')): return target
        if target.startswith('#'): return REPOSITORY+'/blob/'+self.document_ref+'/'+self.markdown.relative_to(self.root).as_posix()+target
        parts=urlsplit(target)
        p=(self.markdown.parent/parts.path).resolve()
        rel=p.relative_to(self.root).as_posix()
        return REPOSITORY+'/blob/'+self.document_ref+'/'+quote(rel,safe='/')+('#'+parts.fragment if parts.fragment else '')

    def inline(self, p, text, size=None, bold=False, italic=False):
        pos=0
        for m in INLINE.finditer(text):
            if m.start()>pos: set_font(p.add_run(text[pos:m.start()]),size,bold,italic)
            if m.group(1) is not None:
                label,target=m.group(1),self.link_target(m.group(2))
                h=OxmlElement('w:hyperlink');h.set(qn('r:id'),p.part.relate_to(target,RT.HYPERLINK,is_external=True))
                r=OxmlElement('w:r');pr=OxmlElement('w:rPr')
                rf=OxmlElement('w:rFonts');rf.set(qn('w:ascii'),'Times New Roman');rf.set(qn('w:hAnsi'),'Times New Roman');pr.append(rf)
                c=OxmlElement('w:color');c.set(qn('w:val'),'1F4E79');pr.append(c)
                u=OxmlElement('w:u');u.set(qn('w:val'),'single');pr.append(u)
                sz=OxmlElement('w:sz');sz.set(qn('w:val'),str(round((size or 12)*2)));pr.append(sz)
                if bold: pr.append(OxmlElement('w:b'))
                if italic: pr.append(OxmlElement('w:i'))
                r.append(pr);t=OxmlElement('w:t');t.text=label;r.append(t);h.append(r);p._p.append(h)
                self.links.append({'label':label,'target':target})
            elif m.group(3) is not None: self.inline(p,m.group(3),size,True,italic)
            elif m.group(4) is not None:
                r=p.add_run(m.group(4));set_font(r,size or 10.5,bold,italic)
            else: self.inline(p,m.group(5),size,bold,True)
            pos=m.end()
        if pos<len(text): set_font(p.add_run(text[pos:]),size,bold,italic)

    def figure(self, alt, target):
        path=(self.markdown.parent/target).resolve()
        if not path.is_file(): raise ValueError('Missing image: '+str(path))
        with Image.open(path) as im: pxw,pxh=im.size
        # Portrait UI screenshots remain legible without exceeding the text area.
        maxw,maxh=6.35,6.4
        width=min(maxw,maxh*pxw/pxh)
        p=self.doc.add_paragraph();p.alignment=WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.keep_with_next=True;p.paragraph_format.space_before=Pt(6)
        pic=p.add_run().add_picture(str(path),width=Inches(width))
        pic._inline.docPr.set('descr',alt)
        pic._inline.docPr.set('title',alt)
        self.images.append({'path':path.relative_to(self.root).as_posix(),'title':alt,'sha256':sha256(path),'pixel_width':pxw,'pixel_height':pxh,'width_inches':width,'height_inches':width*pxh/pxw})

    def table(self, lines):
        rows=[[c.strip() for c in line.strip().strip('|').split('|')] for line in lines]
        rows=[r for r in rows if not all(re.fullmatch(r':?-{3,}:?',c.replace(' ','')) for c in r)]
        n=len(rows[0]); assert n>1 and all(len(r)==n for r in rows)
        if n==2: weights=[0.29,0.71]
        elif n==3: weights=[0.22,0.41,0.37]
        elif n==4: weights=[0.12,0.20,0.24,0.44]
        elif n==5: weights=[0.08,0.19,0.25,0.21,0.27]
        else: weights=[1/n]*n
        width=6.46
        t=self.doc.add_table(rows=0,cols=n);t.alignment=WD_TABLE_ALIGNMENT.CENTER;t.autofit=False
        for col,w in zip(t.columns,weights):col.width=Inches(width*w)
        borders=OxmlElement('w:tblBorders')
        for name in ['top','left','bottom','right','insideH','insideV']:
            b=OxmlElement('w:'+name);b.set(qn('w:val'),'single');b.set(qn('w:sz'),'4');b.set(qn('w:color'),'D9D9D9');borders.append(b)
        t._tbl.tblPr.append(borders)
        for ri,row in enumerate(rows):
            cells=t.add_row().cells
            trpr=t.rows[-1]._tr.get_or_add_trPr()
            # Keep each compact comparison row intact across a page boundary.
            trpr.append(OxmlElement('w:cantSplit'))
            if ri==0:
                repeat=OxmlElement('w:tblHeader');trpr.append(repeat)
            for ci,(cell,text,w) in enumerate(zip(cells,row,weights)):
                cell.width=Inches(width*w);cell.vertical_alignment=WD_CELL_VERTICAL_ALIGNMENT.CENTER
                pr=cell._tc.get_or_add_tcPr()
                margin=OxmlElement('w:tcMar')
                for side,value in [('top',90),('bottom',90),('left',100),('right',100)]:
                    e=OxmlElement('w:'+side);e.set(qn('w:w'),str(value));e.set(qn('w:type'),'dxa');margin.append(e)
                pr.append(margin)
                sh=OxmlElement('w:shd');sh.set(qn('w:fill'),'DCE6F1' if ri==0 else ('F5F7FA' if ri%2==0 else 'FFFFFF'));pr.append(sh)
                p=cell.paragraphs[0];p.paragraph_format.space_after=Pt(2);p.paragraph_format.line_spacing=1.03
                p.paragraph_format.keep_with_next=(ri==0)
                if ci==0 and len(text)<22:p.alignment=WD_ALIGN_PARAGRAPH.CENTER
                self.inline(p,text,10.5 if n>=4 else 11,bold=ri==0)
        spacer=self.doc.add_paragraph();spacer.paragraph_format.space_after=Pt(3);spacer.paragraph_format.space_before=Pt(0)
        spacer.paragraph_format.line_spacing=0.3

    def build(self):
        lines=self.markdown.read_text(encoding='utf-8').splitlines();i=0
        while i<len(lines):
            line=lines[i].strip()
            if not line:i+=1;continue
            if line.startswith('<!--'):
                i+=1;continue
            if line.startswith('|') and i+1<len(lines) and re.match(r'^\s*\|?\s*:?-{3,}',lines[i+1]):
                table=[]
                while i<len(lines) and lines[i].strip().startswith('|'):table.append(lines[i]);i+=1
                self.table(table);continue
            image=re.fullmatch(r'!\[([^\]]*)\]\(([^)]+)\)',line)
            if image:self.figure(*image.groups());i+=1;continue
            h=re.match(r'^(#{1,6})\s+(.+)$',line)
            if h:
                level=len(h.group(1));style='Title' if level==1 else 'Heading '+str(min(level-1,3))
                p=self.doc.add_paragraph(style=style);self.inline(p,h.group(2),self.doc.styles[style].font.size.pt,bold=True)
                i+=1;continue
            if re.fullmatch(r'[-*_]{3,}',line):i+=1;continue
            if line.startswith('```'):
                i+=1;code=[]
                while i<len(lines) and not lines[i].startswith('```'):code.append(lines[i]);i+=1
                for c in code:
                    p=self.doc.add_paragraph();self.inline(p,c,10.5)
                i+=1;continue
            listitem=re.match(r'^(?:[-*]|\d+[.)])\s+(.+)$',line)
            if listitem:
                p=self.doc.add_paragraph(style='List Number' if line[0].isdigit() else 'List Bullet')
                self.inline(p,listitem.group(1));i+=1;continue
            paragraph=[line.removeprefix('> ')]
            i+=1
            while i<len(lines) and lines[i].strip() and not re.match(r'^(?:#|\||!\[|[-*] |\d+[.)] |```|<!--)',lines[i].strip()):
                paragraph.append(lines[i].strip().removeprefix('> '));i+=1
            caption=bool(re.match(r'^Hình \d+\.',paragraph[0]))
            p=self.doc.add_paragraph(style='Caption' if caption else 'Normal')
            self.inline(p,' '.join(paragraph),10.5 if caption else None,italic=caption)
            if caption:p.paragraph_format.keep_together=True
        return self.doc


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--markdown',type=Path,default=Path(__file__).with_name('trang-khao-sat-giao-dien-254.md'))
    p.add_argument('--evidence',type=Path,default=Path(__file__).with_name('trang-254-ui-evidence.json'))
    p.add_argument('--document-ref',default='feat/trang-ui-completion-20261129')
    args=p.parse_args()
    evidence=json.loads(args.evidence.read_text(encoding='utf-8'))
    if evidence['source_commit']!=SOURCE: raise ValueError('Evidence source does not match reviewed application commit')
    b=Builder(args.markdown,evidence,args.document_ref);doc=b.build()
    if len(b.images)!=8: raise ValueError('Report must contain the eight reviewed evidence figures')
    expected={s['sha256'] for s in evidence['screenshots']}
    if {s['sha256'] for s in b.images}!=expected:raise ValueError('Figure hashes differ from evidence manifest')
    output=args.markdown.with_suffix('.docx');doc.save(output)
    manifest={'schema_version':2,'source_commit':SOURCE,'document_ref':args.document_ref,'built_at':datetime.now(timezone.utc).isoformat(),'reconstruction':'New report version rebuilt from pinned source and byte-identical recovered CI figures. It is not the unavailable original Word binary.','markdown':{'path':args.markdown.name,'sha256':sha256(args.markdown)},'document':{'path':output.name,'sha256':sha256(output),'bytes':output.stat().st_size},'generator':{'path':Path(__file__).name,'sha256':sha256(Path(__file__))},'evidence':{'path':args.evidence.name,'sha256':sha256(args.evidence)},'figures':b.images,'external_links':b.links,'qa_status':'REQUIRES_RENDER_AND_VISUAL_REVIEW'}
    output.with_suffix('.manifest.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
    print(json.dumps({'document':str(output),'sha256':manifest['document']['sha256'],'figures':len(b.images)},ensure_ascii=False))


if __name__=='__main__':main()
