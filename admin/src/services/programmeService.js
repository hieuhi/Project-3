import { apiRequest } from "./api";

export function getAll() {
  return apiRequest("/api/programmes");
}

export function create(data) {
  return apiRequest("/api/programmes", {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export function update(id, data) {
  return apiRequest(`/api/programmes/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}

export function remove(id) {
  return apiRequest(`/api/programmes/${id}`, { method: "DELETE" });
}

export function uploadFile(file) {
  const formData = new FormData();
  formData.append("file", file);
  return apiRequest("/api/files/upload", {
    method: "POST",
    body: formData,
  });
}