import { apiRequest } from "./api";

export function getMembers() {
  return apiRequest("/api/members");
}

export function updateMemberStatus(id, isActive) {
  return apiRequest(`/api/members/${id}/status`, {
    method: "PUT",
    body: JSON.stringify({ isActive }),
  });
}
