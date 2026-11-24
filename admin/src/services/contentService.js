import { apiRequest } from "./api";

// --- ABOUT US ---
export function getAboutUs() {
  return apiRequest("/api/about-us");
}

export function updateAboutUs(id, data) {
  return apiRequest(`/api/about-us/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });
}

// --- CONTACT US ---
export function getContactUs() {
  return apiRequest("/api/contact-us");
}

export function updateContactUs(data) {
  return apiRequest("/api/contact-us", {
    method: "PUT",
    body: JSON.stringify(data),
  });
}