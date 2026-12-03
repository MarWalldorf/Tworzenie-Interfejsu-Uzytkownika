import React from 'react';
import { BrowserRouter, Routes, Route, Link } from 'react-router-dom';
import { TestComponent } from './components/TestComponent';
import BrylyComponent from './components/BrylyComponent';

export default function App() {
    const navStyle = {
        backgroundColor: '#2c3e50',
        padding: '15px 20px',
        display: 'flex',
        gap: '20px',
        marginBottom: '20px',
    };

    const linkStyle = {
        color: 'white',
        textDecoration: 'none',
        fontSize: '18px',
        fontWeight: 'bold',
        padding: '6px 12px',
        borderRadius: '4px',
        backgroundColor: '#34495e',
    };

    return (
        <BrowserRouter>
            <nav style={navStyle}>
                <Link to="/test" style={linkStyle}>
                    Test wiedzy IT
                </Link>
                <Link to="/bryly" style={linkStyle}>
                    Bryły geometryczne
                </Link>
            </nav>

            <main>
                <Routes>
                    <Route path="/" element={<TestComponent />} />
                    <Route path="/test" element={<TestComponent />} />
                    <Route path="/bryly" element={<BrylyComponent />} />
                </Routes>
            </main>
        </BrowserRouter>
    );
}