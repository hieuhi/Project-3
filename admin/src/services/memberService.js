import { apiRequest } from "./api";

export function getMembers() {
  return apiRequest("/api/members");
}