const API_BASE_URL = import.meta.env.VITE_API_URL ?? "http://localhost:5187";

async function fetchReceipt(receiptId: string, token: string) {
  const response = await fetch(`${API_BASE_URL}/api/receipts/${receiptId}/download`, {
    headers: {
      Authorization: `Bearer ${token}`
    }
  });

  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || "Beleg konnte nicht geladen werden.");
  }

  const blob = await response.blob();
  const contentDisposition = response.headers.get("content-disposition");
  const fileNameMatch = contentDisposition?.match(/filename\*?=(?:UTF-8'')?"?([^";]+)/i);
  const fileName = fileNameMatch?.[1] ?? "beleg";

  return {
    blob,
    fileName: decodeURIComponent(fileName)
  };
}

export async function downloadReceipt(receiptId: string, token: string) {
  const { blob, fileName } = await fetchReceipt(receiptId, token);
  const objectUrl = URL.createObjectURL(blob);
  const link = document.createElement("a");
  link.href = objectUrl;
  link.download = fileName;
  link.click();
  URL.revokeObjectURL(objectUrl);
}

export async function loadReceiptPreviewUrl(receiptId: string, token: string) {
  const { blob } = await fetchReceipt(receiptId, token);
  return URL.createObjectURL(blob);
}