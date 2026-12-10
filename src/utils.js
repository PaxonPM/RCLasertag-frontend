export const formatNumber = (n) => Number(n).toLocaleString('da-DK'); // 3891 -> 3.891
export const formatDate = (iso) => new Date(iso).toLocaleDateString('da-DK');
export const initials = (name) => name.slice(0, 2).toUpperCase();
