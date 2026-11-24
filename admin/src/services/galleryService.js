import { apiRequest } from "./api";

export function getAll() {
  return apiRequest("/api/gallery");
}

export function create(data) {
  return apiRequest("/api/gallery", {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export function update(id, data) {
  return apiRequest(`/api/gallery/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}

export function remove(id) {
  return apiRequest(`/api/gallery/${id}`, { method: "DELETE" });
}

export function uploadFile(file) {
  const formData = new FormData();
  formData.append("file", file);
  return apiRequest("/api/files/upload", {
    method: "POST",
    body: formData,
  });
}