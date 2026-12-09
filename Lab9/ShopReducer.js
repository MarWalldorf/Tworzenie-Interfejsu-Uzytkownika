export const initialState = {
    laptops: [],
    editedRecord: false
};

export const shopReducer = (state, action) => {
    const { type, payload } = action;

    switch (type) {
        case "SET_LAPTOPS":
            return {
                ...state,
                laptops: payload
            };
        case "ADD_LAPTOP":
            return {
                ...state,
                laptops: [...state.laptops, payload]
            };
        case "REMOVE_LAPTOP":
            return {
                ...state,
                laptops: state.laptops.filter((item) => item.id !== payload)
            };
        case "UPDATE_LAPTOP":
            return {
                ...state,
                laptops: state.laptops.map((item) => (item.id === payload.id ? payload : item))
            };
        case "SET_EDITED":
            return {
                ...state,
                editedRecord: true
            };
        case "CLEAR_EDITED":
            return {
                ...state,
                editedRecord: false
            };
        default:
            return state;
    }
};