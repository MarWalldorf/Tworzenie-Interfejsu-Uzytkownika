import { useContext, createContext } from 'react';

export const ShopContext = createContext();

export function useShopContext() {
    const context = useContext(ShopContext);
    if (!context) {
        throw new Error('useShopContext must be used within a ShopProvider');
    }
    return context;
}