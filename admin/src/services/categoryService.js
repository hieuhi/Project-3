import { apiRequest } from "./api";

export function getActive() {
  return apiRequest("/api/categories");
}

export function create(data) {
  return apiRequest("/api/categories", {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export function update(id, data) {
  return apiRequest(`/api/categories/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}

export function remove(id) {
  return apiRequest(`/api/categories/${id}`, { method: "DELETE" });
}