/** Contracts returned by the public QR endpoints (US-01). */

export interface EnterTableSessionResponse {
  sessionId: string;
  sessionToken: string;
  expiresAtUtc: string;
  isNewSession: boolean;
  tableCode: string;
  tableName: string;
}

export interface CurrentSessionResponse {
  sessionId: string;
  tableCode: string;
  tableName: string;
  status: 'Open' | 'Closed' | 'Merged';
  openedAtUtc: string;
  expiresAtUtc: string;
  closedAtUtc: string | null;
  orders: CurrentSessionOrderResponse[];
  subtotalAmount: number;
  discountAmount: number;
  payableAmount: number;
  appliedVoucherCode: string | null;
}

export interface CurrentSessionOrderResponse {
  orderId: string;
  orderNumber: string;
  status: string;
  totalAmount: number;
  createdAtUtc: string;
}

export interface PublicMenuResponse {
  categories: MenuCategory[];
}

export interface MenuCategory {
  id: string;
  name: string;
  sortOrder: number;
  items: MenuItem[];
}

export interface MenuItem {
  id: string;
  name: string;
  description: string | null;
  basePrice: number;
  imageUrl: string | null;
  isAvailable: boolean;
  optionGroups: MenuOptionGroup[];
}

export interface MenuOptionGroup {
  id: string;
  type: 'Size' | 'Topping' | 'Sugar' | 'Ice' | string;
  name: string;
  isRequired: boolean;
  maxSelections: number;
  options: MenuOption[];
}

export interface MenuOption {
  id: string;
  name: string;
  priceDelta: number;
  isDefault: boolean;
}
