import { useReducer } from 'react';
import { shopReducer, initialState } from './ShopReducer';
import { ShopContext } from './ShopContext';

function ShopProvider({ children }) {
    const [state, dispatch] = useReducer(shopReducer, initialState);

    return (
        <ShopContext.Provider value={{ state, dispatch }}>
            {children}
        </ShopContext.Provider>
    );
}

export default ShopProvider;