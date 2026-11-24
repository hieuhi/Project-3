import { apiRequest } from "./api";

export function getAllInterests() {
  return apiRequest("/api/programme-interests");
}

export function updateInterestStatus(id, status) {
  return apiRequest(`/api/programme-interests/${id}/status`, {
    method: "PUT",
    body: JSON.stringify({ status }),
  });
}