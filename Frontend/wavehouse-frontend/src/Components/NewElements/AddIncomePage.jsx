import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { Container, Form, Button, Table, Alert, Spinner, Row, Col } from 'react-bootstrap';
import DocumentHttpService from '../../Services/DocumentHttpService';
import ResourceHttpService from '../../Services/ResourceHttpService';

export default function AddIncomePage() {
  const navigate = useNavigate();
  const [documentNumber, setDocumentNumber] = useState('');
  const [resources, setResources] = useState([]);
  const [selectedResource, setSelectedResource] = useState('');
  const [documentResources, setDocumentResources] = useState([]);
  const [amount, setAmount] = useState('');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState(null);

  useEffect(() => {
    const fetchResources = async () => {
      try {
        setLoading(true);
        const data = await ResourceHttpService.getResourcesWithPossibleUnits();
        setResources(data);
        if (data.length > 0) {
          setSelectedResource(data[0].id);
        }
      } catch (err) {
        setError('Не удалось загрузить список ресурсов');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };

    fetchResources();
  }, []);

  const handleAddResource = () => {
    const numericAmount = parseInt(amount);
    if (!selectedResource || isNaN(numericAmount)) {
      setError('Выберите ресурс и укажите количество');
      return;
    }

    if (numericAmount <= 0) {
      setError('Количество должно быть положительным числом');
      return;
    }

    const resource = resources.find(r => r.id === selectedResource);
    if (!resource) return;

    const newDocumentResource = {
      resourceId: resource.id,
      resourceName: resource.name,
      measureUnitId: resource.measureUnitId,
      measureUnitName: resource.measureUnitName,
      amount: numericAmount
    };

    setDocumentResources([...documentResources, newDocumentResource]);
    setAmount('');
    setError(null);
  };

  const handleRemoveResource = (index) => {
    const newResources = [...documentResources];
    newResources.splice(index, 1);
    setDocumentResources(newResources);
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    if (!documentNumber.trim()) {
      setError('Укажите номер документа');
      return;
    }

    try {
      setLoading(true);
      setError(null);

      await DocumentHttpService.create({
        number: documentNumber,
        date: new Date().toISOString(),
        resources: documentResources.map(r => ({
          resourceId: r.resourceId,
          measureUnitId: r.measureUnitId,
          amount: r.amount
        }))
      });

      navigate('/incomes');
    } catch (err) {
      setError('Не удалось создать документ');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  if (loading && resources.length === 0) {
    return (
      <Container className="text-center mt-5">
        <Spinner animation="border" />
      </Container>
    );
  }

  return (
    <Container className="mt-4">
      <h1 className="mb-4">Создание документа поступления</h1>

      {error && (
        <Alert variant="danger" dismissible onClose={() => setError(null)}>
          {error}
        </Alert>
      )}

      <Form onSubmit={handleSubmit}>
        <Form.Group className="mb-4">
          <Form.Label>Номер документа</Form.Label>
          <Form.Control
            type="text"
            value={documentNumber}
            onChange={(e) => setDocumentNumber(e.target.value)}
            placeholder="Введите номер документа"
            required
          />
        </Form.Group>

        <h3 className="mb-3">Добавление ресурсов (необязательно)</h3>

        <Row className="mb-3">
          <Col md={5}>
            <Form.Group>
              <Form.Label>Ресурс</Form.Label>
              <Form.Select
                value={selectedResource}
                onChange={(e) => setSelectedResource(e.target.value)}
              >
                {resources.map((resource) => (
                  <option key={resource.id} value={resource.id}>
                    {resource.name} ({resource.measureUnitName})
                  </option>
                ))}
              </Form.Select>
            </Form.Group>
          </Col>

          <Col md={3}>
            <Form.Group>
              <Form.Label>Количество</Form.Label>
              <Form.Control
                type="number"
                min="1"
                value={amount}
                onChange={(e) => setAmount(e.target.value.replace(/^0+/, '') || '')}
                placeholder="Введите количество"
              />
            </Form.Group>
          </Col>

          <Col md={4} className="d-flex align-items-end">
            <Button 
              variant="primary" 
              onClick={handleAddResource}
              className="mb-3"
            >
              Добавить ресурс
            </Button>
          </Col>
        </Row>

        {documentResources.length > 0 ? (
          <Table striped bordered hover className="mb-4">
            <thead>
              <tr>
                <th>Название ресурса</th>
                <th>Единица измерения</th>
                <th>Количество</th>
                <th>Действия</th>
              </tr>
            </thead>
            <tbody>
              {documentResources.map((resource, index) => (
                <tr key={`${resource.resourceId}-${index}`}>
                  <td>{resource.resourceName}</td>
                  <td>{resource.measureUnitName}</td>
                  <td>{resource.amount}</td>
                  <td>
                    <Button
                      variant="danger"
                      size="sm"
                      onClick={() => handleRemoveResource(index)}
                    >
                      Удалить
                    </Button>
                  </td>
                </tr>
              ))}
            </tbody>
          </Table>
        ) : (
          <Alert variant="info" className="mb-4">
            Ресурсы не добавлены (документ можно создать без ресурсов)
          </Alert>
        )}

        <div className="d-flex gap-3">
          <Button 
            variant="success" 
            type="submit"
            disabled={loading}
          >
            {loading ? (
              <>
                <Spinner as="span" size="sm" animation="border" /> Создание...
              </>
            ) : (
              'Создать документ'
            )}
          </Button>

          <Button 
            variant="secondary" 
            onClick={() => navigate('/incomes')}
          >
            Отмена
          </Button>
        </div>
      </Form>
    </Container>
  );
}