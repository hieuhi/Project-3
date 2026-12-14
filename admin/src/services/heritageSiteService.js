import { apiRequest } from "./api";

export function getPaged(page = 1, pageSize = 10, search = "", categoryId = null) {
  let q = `/api/heritage-sites?page=${page}&pageSize=${pageSize}`;
  if (search) q += `&search=${encodeURIComponent(search)}`;
  if (categoryId) q += `&categoryId=${categoryId}`;
  return apiRequest(q);
}

export function getById(id) {
  return apiRequest(`/api/heritage-sites/id/${id}`);
}

export function create(data) {
  return apiRequest("/api/heritage-sites", {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export function update(id, data) {
  return apiRequest(`/api/heritage-sites/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}

export function remove(id) {
  return apiRequest(`/api/heritage-sites/${id}`, { method: "DELETE" });
}

// --- Image Management ---

export function uploadFile(file) {
  const formData = new FormData();
  formData.append("file", file);
  return apiRequest("/api/files/upload", {
    method: "POST",
    body: formData,
  });
}

export function addSiteImage(siteId, data) {
  return apiRequest(`/api/heritage-sites/${siteId}/images`, {
    method: "POST",
    body: JSON.stringify(data),
  });
}

export function deleteSiteImage(imageId) {
  return apiRequest(`/api/heritage-sites/images/${imageId}`, {
    method: "DELETE",
  });
}

export function setPrimaryImage(imageId) {
  return apiRequest(`/api/heritage-sites/images/${imageId}/primary`, {
    method: "PUT",
  });
}