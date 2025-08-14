import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { 
  Container, 
  Spinner, 
  Alert, 
  Table, 
  Button,
  Dropdown,
  Badge
} from 'react-bootstrap';
import ResourceHttpService from '../../Services/ResourceHttpService';
import MeasureUnitHttpService from '../../Services/MeasureUnitHttpService';

export default function ResourcesPage() {
  const [resources, setResources] = useState([]);
  const [filteredResources, setFilteredResources] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showArchived, setShowArchived] = useState(false);
  const [measureUnits, setMeasureUnits] = useState([]);
  const [selectedUnitIds, setSelectedUnitIds] = useState([]);
  const navigate = useNavigate();

  const fetchData = async (isArchived) => {
    try {
      setLoading(true);
      
      const resourcesData = isArchived 
        ? await ResourceHttpService.getArchive()
        : await ResourceHttpService.getActive();
      
      setResources(resourcesData);
      setFilteredResources(resourcesData);
      
      const units = await MeasureUnitHttpService.getAll();
      setMeasureUnits(units);
      
      setError(null);
    } catch (err) {
      setError('Не удалось загрузить данные. Попробуйте позже.');
      console.error('Ошибка загрузки данных:', err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData(showArchived);
  }, [showArchived]);

  const handleToggleArchive = () => {
    setShowArchived(!showArchived);
    setSelectedUnitIds([]);
  };

  const handleRowClick = (resourceId) => {
    navigate(`/resources/${resourceId}`);
  };

  const toggleUnitSelection = (unitId) => {
    setSelectedUnitIds(prev => {
      if (prev.includes(unitId)) {
        return prev.filter(id => id !== unitId);
      } else {
        return [...prev, unitId];
      }
    });
  };

  const applyFilters = async () => {
    try {
      setLoading(true);
      
      if (selectedUnitIds.length > 0) {
        const filtered = await ResourceHttpService.filterByMeasureUnits(selectedUnitIds);
        setFilteredResources(filtered);
      } else {
        setFilteredResources(resources);
      }
      
    } catch (err) {
      setError('Ошибка фильтрации: ' + err.message);
      console.error('Ошибка фильтрации:', err);
    } finally {
      setLoading(false);
    }
  };

  const resetFilters = () => {
    setSelectedUnitIds([]);
    setFilteredResources(resources);
  };

  if (loading) {
    return (
      <Container className="text-center mt-5">
        <Spinner animation="border" role="status">
          <span className="visually-hidden">Загрузка...</span>
        </Spinner>
      </Container>
    );
  }

  if (error) {
    return (
      <Container className="mt-5">
        <Alert variant="danger">{error}</Alert>
      </Container>
    );
  }

  return (
    <Container className="mt-4">
      <h1 className="mb-4">Ресурсы</h1>

      <div className="mb-4 d-flex justify-content-between align-items-center">
        <div className="d-flex gap-2">
          <Button
            variant="success"
            onClick={() => navigate('/resources/new')}
          >
            Добавить ресурс
          </Button>
          
          <Button
            variant="primary"
            onClick={handleToggleArchive}
            className="text-white"
          >
            {showArchived ? "Активные" : "Архив"}
          </Button>
        </div>

        <div className="d-flex align-items-center gap-2">
          <Dropdown>
            <Dropdown.Toggle variant="outline-primary" className="d-flex align-items-center">
              <span>Единицы измерения</span>
              {selectedUnitIds.length > 0 && (
                <Badge bg="primary" className="ms-2">{selectedUnitIds.length}</Badge>
              )}
            </Dropdown.Toggle>
            <Dropdown.Menu style={{ maxHeight: '300px', overflowY: 'auto' }}>
              {measureUnits.map(unit => (
                <Dropdown.Item 
                  key={unit.id} 
                  onClick={() => toggleUnitSelection(unit.id)}
                  active={selectedUnitIds.includes(unit.id)}
                >
                  {unit.name}
                </Dropdown.Item>
              ))}
            </Dropdown.Menu>
          </Dropdown>

          <Button
            variant="primary"
            onClick={applyFilters}
            disabled={loading || selectedUnitIds.length === 0}
          >
            Применить
          </Button>

          <Button
            variant="outline-secondary"
            onClick={resetFilters}
            disabled={selectedUnitIds.length === 0}
          >
            Сбросить
          </Button>
        </div>
      </div>

      <Table striped bordered hover responsive>
        <thead>
          <tr>
            <th className='fs-2'>Название</th>
            <th className='fs-2'>Единица измерения</th>
            <th className='fs-2'>Количество</th>
          </tr>
        </thead>
        <tbody>
          {filteredResources.length > 0 ? (
            filteredResources.map((resource) => (
              <tr
                key={resource.id}
                onClick={() => handleRowClick(resource.id)}
                style={{ cursor: 'pointer' }}
                className='fs-3'
              >
                <td>{resource.name}</td>
                <td>{resource.unitName}</td>
                <td>{resource.amount > 0 ? resource.amount : 0}</td>
              </tr>
            ))
          ) : (
            <tr>
              <td colSpan={3} className="text-center fs-3">
                {resources.length === 0 
                  ? (showArchived ? "Нет архивных ресурсов" : "Нет активных ресурсов")
                  : "Нет ресурсов по выбранным фильтрам"}
              </td>
            </tr>
          )}
        </tbody>
      </Table>
    </Container>
  );
}