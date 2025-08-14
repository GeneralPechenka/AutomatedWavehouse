import React, { useState } from 'react';
import { Container, Form, Button, Alert, Spinner } from 'react-bootstrap';
import { useNavigate } from 'react-router-dom';
import MeasureUnitHttpService from '../../Services/MeasureUnitHttpService';

export default function CreateMeasureUnitPage() {
    const [name, setName] = useState('');
    const [isLoading, setIsLoading] = useState(false);
    const [apiResponse, setApiResponse] = useState(null);
    const navigate = useNavigate();

    const handleSubmit = async (e) => {
        e.preventDefault();
        
        if (!name.trim()) {
            setApiResponse({ status: 400, message: 'Название не может быть пустым' });
            return;
        }

        setIsLoading(true);
        setApiResponse(null);

        const result = await MeasureUnitHttpService.create(name);
        setApiResponse(result);

        if (result.status === 200) {
            setTimeout(() => navigate('/units'), 1500);
        }

        setIsLoading(false);
    };

    return (
        <Container className="mt-5" style={{ maxWidth: '600px' }}>
            <h1 className="text-center mb-4">Новая единица измерения</h1>
            
            <Form onSubmit={handleSubmit}>
                {apiResponse && (
                    <Alert 
                        variant={apiResponse.status === 200 ? 'success' : 'danger'}
                        dismissible
                        onClose={() => setApiResponse(null)}
                    >
                        {apiResponse.status === 200 
                            ? 'Единица измерения успешно добавлена' 
                            : apiResponse.message}
                    </Alert>
                )}

                <Form.Group className="mb-4">
                    <Form.Label>Название единицы измерения</Form.Label>
                    <Form.Control
                        type="text"
                        placeholder="Введите название"
                        value={name}
                        onChange={(e) => setName(e.target.value)}
                        disabled={isLoading}
                    />
                </Form.Group>

                <div className="d-grid">
                    <Button 
                        variant="primary" 
                        type="submit"
                        disabled={isLoading}
                        size="lg"
                    >
                        {isLoading ? (
                            <Spinner size="sm" animation="border" className="me-2"/>
                        ) : null}
                        {isLoading ? 'Создание...' : 'Добавить'}
                    </Button>
                </div>
            </Form>
        </Container>
    );
}