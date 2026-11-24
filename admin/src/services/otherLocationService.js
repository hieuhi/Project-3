import { apiRequest } from "./api";

export function getAll() {
  return apiRequest("/api/other-locations");
}

export function create(data) {
  return apiRequest("/api/other-locations", {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export function update(id, data) {
  return apiRequest(`/api/other-locations/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}

export function remove(id) {
  return apiRequest(`/api/other-locations/${id}`, { method: "DELETE" });
}

export function uploadFile(file) {
  const formData = new FormData();
  formData.append("file", file);
  return apiRequest("/api/files/upload", {
    method: "POST",
    body: formData,
  });
}

export function addSiteImage(siteId, data) {
  return apiRequest(`/api/other-locations/${siteId}/images`, {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export function deleteSiteImage(imageId) {
  return apiRequest(`/api/other-locations/images/${imageId}`, {
    method: "DELETE",
  });
}