import React from 'react';
import { NavLink } from 'react-router-dom';
import { Navbar, Nav, Container } from 'react-bootstrap';
import './Styles/CustomNavbar.css';

export default function CustomNavbar() {
  return (
    <Navbar expand="lg" bg="primary" variant="dark" style={{ height: '70px' }} fixed="top" className='custom-navbar'>
      <Container fluid> 
        <Navbar.Brand href="/" className='fs-2 ms'>Склад</Navbar.Brand> 
        <Nav className="mx-auto"> 
          <Nav.Link 
            as={NavLink} 
            to="/resources" 
            className={({ isActive }) => isActive ? "active-nav-link nav-link" : "nav-link"}
          >
            Ресурсы
          </Nav.Link>
          <Nav.Link 
            as={NavLink} 
            to="/units" 
            className={({ isActive }) => isActive ? "active-nav-link nav-link" : "nav-link"}
          >
            Единицы измерения
          </Nav.Link>
          <Nav.Link 
            as={NavLink} 
            to="/incomes" 
            className={({ isActive }) => isActive ? "active-nav-link nav-link" : "nav-link"}
          >
            Поступления
          </Nav.Link>
        </Nav>
      </Container>
    </Navbar>
  );
}