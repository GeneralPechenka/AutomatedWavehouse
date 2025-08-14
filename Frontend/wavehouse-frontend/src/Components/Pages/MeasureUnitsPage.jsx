import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { Container, Spinner, Alert, Table, Button } from 'react-bootstrap';
import MeasureUnitHttpService from '../../Services/MeasureUnitHttpService';

export default function MeasureUnitsPage() {
  const [units, setUnits] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showArchived, setShowArchived] = useState(false);
  const navigate = useNavigate();

  const fetchUnits = async (isArchived) => {
    try {
      setLoading(true);
      const data = isArchived
        ? await MeasureUnitHttpService.getArchive()
        : await MeasureUnitHttpService.getActive();
      setUnits(data);
      setError(null);
    } catch (err) {
      setError('Не удалось загрузить единицы измерения. Попробуйте позже.');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchUnits(showArchived);
  }, [showArchived]);

  const handleToggleArchive = () => {
    setShowArchived(!showArchived);
  };

  const handleRowClick = (unitId, e) => {

    if (e.target.tagName === 'TD') {
      navigate(`/units/${unitId}`);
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
      <h1 className="mb-4">Единицы измерения</h1>

      <div className="mb-4 d-flex gap-2">
        <Button
          variant="success"
          onClick={() => navigate('/units/new')}
          size="lg"
        >
          Добавить единицу измерения
        </Button>

        <Button
          variant={"primary"}
          onClick={handleToggleArchive}
          size="lg"
        >
          {showArchived ? "Активные" : "Архив"}
        </Button>
      </div>

      <Table striped bordered hover responsive>
        <thead>
          <tr>
            <th className='fs-2'>Название</th>
          </tr>
        </thead>
        <tbody>
          {units.length > 0 ? (
            units.map((unit) => (
              <tr
                key={unit.id}
                onClick={(e) => handleRowClick(unit.id, e)}
                style={{ cursor: 'pointer' }}
                className='fs-3'
              >
                <td>{unit.name}</td>
              </tr>
            ))
          ) : (
            <tr>
              <td className="text-center fs-3">
                {showArchived ? "Нет архивных единиц измерения" : "Нет активных единиц измерения"}
              </td>
            </tr>
          )}
        </tbody>
      </Table>
    </Container>
  );
}