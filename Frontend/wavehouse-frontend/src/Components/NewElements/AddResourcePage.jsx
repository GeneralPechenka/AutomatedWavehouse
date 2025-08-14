import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { Container, Form, Button, Alert, Spinner } from 'react-bootstrap';
import ResourceHttpService from '../../Services/ResourceHttpService';
import MeasureUnitHttpService from '../../Services/MeasureUnitHttpService';

export default function AddResourcePage() {
    const navigate = useNavigate();
    const [name, setName] = useState('');
    const [unitId, setUnitId] = useState('');
    const [amount, setAmount] = useState(0);
    const [units, setUnits] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [success, setSuccess] = useState(null);
    const [isSubmitting, setIsSubmitting] = useState(false);

    useEffect(() => {
        const fetchActiveUnits = async () => {
            try {
                const data = await MeasureUnitHttpService.getActive();
                setUnits(data);
                if (data.length > 0) {
                    setUnitId(data[0].id);
                }
            } catch (err) {
                setError('Не удалось загрузить единицы измерения');
            } finally {
                setLoading(false);
            }
        };

        fetchActiveUnits();
    }, []);

    const handleSubmit = async (e) => {
        e.preventDefault();
        
        if (!name.trim()) {
            setError('Название ресурса не может быть пустым');
            return;
        }

        if (!unitId) {
            setError('Необходимо выбрать единицу измерения');
            return;
        }

        if (amount < 0) {
            setError('Количество не может быть отрицательным');
            return;
        }

        try {
            setIsSubmitting(true);
            setError(null);
            
            await ResourceHttpService.create(name.trim(),unitId);

            setSuccess('Ресурс успешно создан');
            setTimeout(() => navigate('/resources'), 2000);
        } catch (err) {
            setError(err.response?.data?.message || 'Ошибка при создании ресурса');
        } finally {
            setIsSubmitting(false);
        }
    };

    if (loading) {
        return (
            <Container className="text-center mt-5">
                <Spinner animation="border" />
            </Container>
        );
    }

    return (
        <Container className="mt-4" style={{ maxWidth: '600px' }}>
            <h1 className="mb-4">Добавление нового ресурса</h1>

            {error && (
                <Alert variant="danger" dismissible onClose={() => setError(null)}>
                    {error}
                </Alert>
            )}

            {success && (
                <Alert variant="success" dismissible onClose={() => setSuccess(null)}>
                    {success}
                </Alert>
            )}

            <Form onSubmit={handleSubmit}>
                <Form.Group className="mb-3">
                    <Form.Label>Название ресурса</Form.Label>
                    <Form.Control
                        type="text"
                        value={name}
                        onChange={(e) => setName(e.target.value)}
                        placeholder="Введите название ресурса"
                    />
                </Form.Group>

                <Form.Group className="mb-3">
                    <Form.Label>Единица измерения</Form.Label>
                    <Form.Select
                        value={unitId}
                        onChange={(e) => setUnitId(e.target.value)}
                        disabled={units.length === 0}
                    >
                        {units.length === 0 ? (
                            <option>Нет доступных единиц измерения</option>
                        ) : (
                            units.map(unit => (
                                <option key={unit.id} value={unit.id}>
                                    {unit.name}
                                </option>
                            ))
                        )}
                    </Form.Select>
                    {units.length === 0 && (
                        <Form.Text className="text-danger">
                            Нет активных единиц измерения. Сначала создайте единицу измерения.
                        </Form.Text>
                    )}
                </Form.Group>


                <div className="d-flex gap-2">
                    <Button 
                        variant="primary" 
                        type="submit"
                        disabled={isSubmitting || units.length === 0}
                    >
                        {isSubmitting ? (
                            <>
                                <Spinner as="span" size="sm" animation="border" className="me-2" />
                                Создание...
                            </>
                        ) : 'Создать ресурс'}
                    </Button>
                    
                    <Button 
                        variant="secondary" 
                        onClick={() => navigate('/resources')}
                        disabled={isSubmitting}
                    >
                        Отмена
                    </Button>
                </div>
            </Form>
        </Container>
    );
}