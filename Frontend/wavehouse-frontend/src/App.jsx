import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import './App.css'
import CustomNavbar from './Components/CustomNavbar';
import IncomesPage from './Components/Pages/IncomesPage';
import MeasureUnitsPage from './Components/Pages/MeasureUnitsPage';
import ResourcesPage from './Components/Pages/ResourcesPage';
import { Container } from 'react-bootstrap';
import AddMeasureUnitPage from './Components/NewElements/AddMeasureUnitPage';
import UnitDetailsPage from './Components/Pages/UnitDetailsPage';
import ResourceDetailsPage from './Components/Pages/ResourceDetailsPage';
import AddResourcePage from './Components/NewElements/AddResourcePage';
import EditResourcePage from './Components/Pages/EditResourcePage';
import IncomeDetailsPage from './Components/Pages/IncomeDetailsPage';
import AddIncomePage from './Components/NewElements/AddIncomePage';
import EditIncomePage from './Components/Pages/EditIncomePage';
function App() {
  return (
    <Router>
      <div className="app">
        <CustomNavbar />
        <Container className="mt-5">
          <Routes>
            <Route path="/resources" element={<ResourcesPage />} />
            <Route path="/resources/new" element={<AddResourcePage />} />
            <Route path="/resources/edit/:id" element={<EditResourcePage />} />
            <Route path="/units" element={<MeasureUnitsPage />} />
            <Route path="/units/new" element={<AddMeasureUnitPage />} />
            <Route path="/units/:id" element={<UnitDetailsPage />} />
            <Route path="/resources/:id" element={<ResourceDetailsPage />} />
            <Route path="/incomes" element={<IncomesPage />} />
            <Route path="/incomes/:id" element={<IncomeDetailsPage />} />
            <Route path="/incomes/new" element={<AddIncomePage />} />
            <Route path="/incomes/edit/:id" element={<EditIncomePage />} />
            <Route path="/" element={<ResourcesPage />} />

          </Routes>
        </Container>
      </div>
    </Router>
  );
}

export default App
