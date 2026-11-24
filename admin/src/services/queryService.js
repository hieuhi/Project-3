import { apiRequest } from "./api";

export function getAll() {
  return apiRequest("/api/queries");
}

export function reply(id, data) {
  return apiRequest(`/api/queries/${id}/reply`, {
    method: "POST",
    body: JSON.stringify(data),
  });
}