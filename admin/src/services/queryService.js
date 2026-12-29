import { apiRequest } from "./api";

export function getAll() {
  return apiRequest("/api/queries");
}

export function getPendingCount() {
  return apiRequest("/api/queries/pending-count");
}

export function reply(id, data) {
  return apiRequest(`/api/queries/${id}/reply`, {
    method: "POST",
    body: JSON.stringify(data),
  });
}