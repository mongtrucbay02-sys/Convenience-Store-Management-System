#!/usr/bin/env bash
# Return the original failure status, or fail a successful rehearsal if cleanup
# cannot be confirmed. Only a successfully created container ID is owned here.
cleanup_demo_container() {
  local original_status=$1
  local owned_container_id=$2
  local evidence_directory=$3
  local final_status=$original_status
  if [[ -z "$owned_container_id" ]]; then
    printf 'container_ownership_not_established=true; no removal attempted\n' >> "$evidence_directory/cleanup.txt"
    return "$final_status"
  fi
  if [[ ! "$owned_container_id" =~ ^[0-9a-f]{64}$ ]]; then
    printf 'container_removed=false; invalid owned container ID; removal refused\n' >> "$evidence_directory/cleanup.txt"
    if [[ "$final_status" -eq 0 ]]; then final_status=1; fi
    return "$final_status"
  fi
  if docker rm -f "$owned_container_id" >/dev/null 2>&1; then
    printf 'container_removed=true; owned disposable cluster removed\n' >> "$evidence_directory/cleanup.txt"
  else
    # An inspect failure cannot distinguish absence from an unavailable daemon.
    # A failed removal therefore always leaves cleanup unverified.
    printf 'container_removed=false; removal failed or could not be verified\n' >> "$evidence_directory/cleanup.txt"
    if [[ "$final_status" -eq 0 ]]; then final_status=1; fi
  fi
  return "$final_status"
}
