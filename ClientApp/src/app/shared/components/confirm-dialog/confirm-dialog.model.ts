export interface ConfirmDialogData {
  title: string;
  message: string;
  confirmText?: string;
  cancelText?: string;
  confirmColor?: 'primary' | 'accent' | 'warn';
  icon?: 'warning' | 'delete' | 'info' | 'success' | 'error'; 
  hideCancel?: boolean; // pentru cazuri de tip "info only"
  width?: string; // opțional, ex: '400px'
}