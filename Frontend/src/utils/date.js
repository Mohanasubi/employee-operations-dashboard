export function formatDateDDMMYYYY(dateString) {
  if (!dateString) return "";
  const d = new Date(dateString);
  if (isNaN(d)) return "";
  const day = String(d.getDate()).padStart(2, "0");
  const month = String(d.getMonth() + 1).padStart(2, "0");
  const year = d.getFullYear();
  return `${day}/${month}/${year}`;
}

export function toApiDateIso(dateStr) {
  if (!dateStr) return null;
  return new Date(dateStr + "T00:00:00").toISOString();
}