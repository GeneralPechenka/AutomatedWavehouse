import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Container,
  Spinner,
  Alert,
  Table,
  Button,
  Form,
  Row,
  Col,
  Badge,
  Dropdown
} from 'react-bootstrap';
import DocumentHttpService from '../../Services/DocumentHttpService';
import ResourceHttpService from '../../Services/ResourceHttpService';

export default function IncomesPage() {
  const [documents, setDocuments] = useState([]);
  const [filteredDocuments, setFilteredDocuments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const navigate = useNavigate();


  const [filters, setFilters] = useState({
    dateFrom: null,
    dateTo: null,
    documentIds: [],
    resourceIds: [],
    measureUnitIds: []
  });


  const [availableData, setAvailableData] = useState({
    documentNumbers: [],
    resources: [],
    measureUnits: []
  });

  const fetchData = async () => {
    try {
      setLoading(true);
      const docs = await DocumentHttpService.getAll();
      setDocuments(docs);
      setFilteredDocuments(docs);

      const resources = await ResourceHttpService.getResourcesWithPossibleUnits();
      const measureUnitsMap = new Map();
      
      resources.forEach(resource => {
        if (resource.measureUnitId && resource.measureUnitName) {
          measureUnitsMap.set(resource.measureUnitId, {
            id: resource.measureUnitId,
            name: resource.measureUnitName
          });
        }
      });

      setAvailableData({
        documentNumbers: [...new Set(docs.map(d => d.number))],
        resources: resources,
        measureUnits: Array.from(measureUnitsMap.values())
      });

      setError(null);
    } catch (err) {
      setError('Не удалось загрузить данные. Попробуйте позже.');
      console.error('Ошибка загрузки данных:', err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchData();
  }, []);

  const applyFilters = async () => {
    try {
      setLoading(true);
      const filtered = await DocumentHttpService.filter(
        filters.documentIds,
        filters.resourceIds,
        filters.measureUnitIds,
        filters.dateFrom || null,
        filters.dateTo || null
      );
      setFilteredDocuments(filtered);
    } catch (err) {
      setError('Ошибка фильтрации: ' + err.message);
      console.error('Ошибка фильтрации:', err);
    } finally {
      setLoading(false);
    }
  };

  const resetFilters = () => {
    setFilters({
      dateFrom: '',
      dateTo: '',
      documentIds: [],
      resourceIds: [],
      measureUnitIds: []
    });
    if (documents) {
      setFilteredDocuments(documents);
    }
  };

  const toggleSelection = (type, id) => {
    setFilters(prev => {
      const currentValues = [...prev[type]];
      const index = currentValues.indexOf(id);
      
      if (index === -1) {
        currentValues.push(id);
      } else {
        currentValues.splice(index, 1);
      }

      return {
        ...prev,
        [type]: currentValues
      };
    });
  };

  const handleRowClick = (documentId) => {
    navigate(`/incomes/${documentId}`);
  };

  const formatDate = (date) => {
    try {
      if (!date) return 'Нет даты';
      if (typeof date === 'string') return new Date(date).toLocaleDateString();
      if (date instanceof Date) return date.toLocaleDateString();
      if (date?.year) return new Date(date.year, date.month - 1, date.day).toLocaleDateString();
      return 'Некорректная дата';
    } catch {
      return 'Некорректная дата';
    }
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
      <h1 className="mb-4">Документы поступления</h1>

      <div className="mb-4 d-flex justify-content-between align-items-center">
        <Button
          variant="success"
          onClick={() => navigate('/incomes/new')}
          className="me-2"
        >
          Создать документ
        </Button>

        <div className="d-flex align-items-center">

          <Button
            variant="outline-secondary"
            onClick={resetFilters}
            disabled={!Object.values(filters).some(f => 
              (Array.isArray(f) ? f.length > 0 : f !== null && f !== '')
            )}
          >
            Сбросить фильтры
          </Button>
        </div>
      </div>

      <div className="mb-4 p-3 border rounded bg-light">
        <Row className="g-3 align-items-end">
          <Col md={2}>
            <Form.Group>
              <Form.Label>Дата от</Form.Label>
              <Form.Control
                type="date"
                value={filters.dateFrom || ''}
                onChange={(e) => setFilters({
                  ...filters, 
                  dateFrom: e.target.value || null
                })}
              />
            </Form.Group>
          </Col>
          <Col md={2}>
            <Form.Group>
              <Form.Label>Дата до</Form.Label>
              <Form.Control
                type="date"
                value={filters.dateTo || ''}
                onChange={(e) => setFilters({
                  ...filters, 
                  dateTo: e.target.value || null
                })}
              />
            </Form.Group>
          </Col>
          <Col md={2}>
            <Form.Group>
              <Form.Label>Документы</Form.Label>
              <Dropdown>
                <Dropdown.Toggle variant="outline-primary" className="w-100 text-start d-flex justify-content-between align-items-center">
                  <span>Документы</span>
                  {filters.documentIds.length > 0 && (
                    <Badge bg="primary" className="ms-2">{filters.documentIds.length}</Badge>
                  )}
                </Dropdown.Toggle>
                <Dropdown.Menu className="w-100 p-2" style={{ maxHeight: '300px', overflowY: 'auto' }}>
                  {documents.map(doc => (
                    <div key={doc.id} className="form-check">
                      <input
                        type="checkbox"
                        className="form-check-input"
                        id={`doc-${doc.id}`}
                        checked={filters.documentIds.includes(doc.id)}
                        onChange={() => toggleSelection('documentIds', doc.id)}
                      />
                      <label className="form-check-label w-100" htmlFor={`doc-${doc.id}`}>
                        {doc.number}
                      </label>
                    </div>
                  ))}
                </Dropdown.Menu>
              </Dropdown>
            </Form.Group>
          </Col>
          <Col md={2}>
            <Form.Group>
              <Form.Label>Ресурсы</Form.Label>
              <Dropdown>
                <Dropdown.Toggle variant="outline-primary" className="w-100 text-start d-flex justify-content-between align-items-center">
                  <span>Ресурсы</span>
                  {filters.resourceIds.length > 0 && (
                    <Badge bg="primary" className="ms-2">{filters.resourceIds.length}</Badge>
                  )}
                </Dropdown.Toggle>
                <Dropdown.Menu className="w-100 p-2" style={{ maxHeight: '300px', overflowY: 'auto' }}>
                  {availableData.resources?.map(resource => (
                    <div key={resource.id} className="form-check">
                      <input
                        type="checkbox"
                        className="form-check-input"
                        id={`res-${resource.id}`}
                        checked={filters.resourceIds.includes(resource.id)}
                        onChange={() => toggleSelection('resourceIds', resource.id)}
                      />
                      <label className="form-check-label w-100" htmlFor={`res-${resource.id}`}>
                        {resource.name}
                      </label>
                    </div>
                  ))}
                </Dropdown.Menu>
              </Dropdown>
            </Form.Group>
          </Col>
          <Col md={2}>
            <Form.Group>
              <Form.Label>Единицы измерения</Form.Label>
              <Dropdown>
                <Dropdown.Toggle variant="outline-primary" className="w-100 text-start d-flex justify-content-between align-items-center">
                  <span>Единицы</span>
                  {filters.measureUnitIds.length > 0 && (
                    <Badge bg="primary" className="ms-2">{filters.measureUnitIds.length}</Badge>
                  )}
                </Dropdown.Toggle>
                <Dropdown.Menu className="w-100 p-2" style={{ maxHeight: '300px', overflowY: 'auto' }}>
                  {availableData.measureUnits?.map(unit => (
                    <div key={unit.id} className="form-check">
                      <input
                        type="checkbox"
                        className="form-check-input"
                        id={`unit-${unit.id}`}
                        checked={filters.measureUnitIds.includes(unit.id)}
                        onChange={() => toggleSelection('measureUnitIds', unit.id)}
                      />
                      <label className="form-check-label w-100" htmlFor={`unit-${unit.id}`}>
                        {unit.name}
                      </label>
                    </div>
                  ))}
                </Dropdown.Menu>
              </Dropdown>
            </Form.Group>
          </Col>
          <Col md={2}>
            <Button 
              variant="primary" 
              onClick={applyFilters}
              className="w-100"
              disabled={loading}
            >
              {loading ? 'Фильтрация...' : 'Применить фильтры'}
            </Button>
          </Col>
        </Row>
      </div>

      <Table striped bordered hover responsive>
        <thead>
          <tr>
            <th className='fs-2'>Номер</th>
            <th className='fs-2'>Дата</th>
            <th className='fs-2'>Количество позиций</th>
          </tr>
        </thead>
        <tbody>
          {filteredDocuments?.length > 0 ? (
            filteredDocuments.map((document) => (
              <tr
                key={document.id}
                onClick={() => handleRowClick(document.id)}
                style={{ cursor: 'pointer' }}
                className='fs-3'
              >
                <td>{document.number}</td>
                <td>{formatDate(document.date)}</td>
                <td>{document.positionAmount || 0}</td>
              </tr>
            ))
          ) : (
            <tr>
              <td colSpan={3} className="text-center fs-3">
                {documents?.length === 0 ? 'Нет документов поступления' : 'Нет документов по выбранным фильтрам'}
              </td>
            </tr>
          )}
        </tbody>
      </Table>
    </Container>
  );
}