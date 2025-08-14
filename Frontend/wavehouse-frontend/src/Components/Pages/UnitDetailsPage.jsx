import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { Container, Alert, Button, Spinner, Form, Modal, Badge } from 'react-bootstrap';
import MeasureUnitHttpService from '../../Services/MeasureUnitHttpService';

export default function UnitDetailsPage() {
    const { id } = useParams();
    const navigate = useNavigate();
    const [unit, setUnit] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [success, setSuccess] = useState(null);
    const [isEditing, setIsEditing] = useState(false);
    const [newName, setNewName] = useState('');
    const [showDeleteModal, setShowDeleteModal] = useState(false);

    useEffect(() => {
        const fetchUnit = async () => {
            try {
                const data = await MeasureUnitHttpService.getById(id);
                setUnit(data);
                setNewName(data.name);
            } catch (err) {
                setError('Не удалось загрузить данные');
            } finally {
                setLoading(false);
            }
        };

        fetchUnit();
    }, [id]);

    const handleEdit = async () => {
        try {
            if (!newName || !newName.trim()) {
                setError('Название не может быть пустым');
                return;
            }
    
            setError(null);
            setSuccess(null);
    
            const response = await MeasureUnitHttpService.edit(id, newName.trim());
            setUnit(prev => ({ ...prev, name: newName.trim() }));
            setIsEditing(false);
            setSuccess(response.message || 'Изменения сохранены');
            
            setTimeout(() => setSuccess(null), 3000);
    
        } catch (err) {
            const errorMessage = err.response?.data?.message 
                || err.response?.data?.errors?.Name?.[0]
                || err.message
                || 'Ошибка при сохранении изменений';
            
            setError(errorMessage);
            
            // Автоматическое скрытие ошибки через 5 секунд
            setTimeout(() => setError(null), 5000);
        }
    };

    const handleArchiveToggle = async () => {
        try {
            const isCurrentlyArchived = unit.state === 1;
            const { success, newState } = await MeasureUnitHttpService.toggleUnitState(
                id,
                !isCurrentlyArchived
            );
    
            if (success) {
                setUnit(prev => ({ ...prev, state: newState }));
                setSuccess(newState === 1 
                    ? 'Единица измерения архивирована' 
                    : 'Единица измерения активирована');
                setTimeout(() => setSuccess(null), 3000);
            }
        } catch (error) {
            setError(error.message || 'Ошибка при изменении статуса');
        }
    };

    const handleDelete = async () => {
        try {
            setError(null);
            setSuccess(null);
            
            const result = await MeasureUnitHttpService.delete(id);
            
            if (result.success) {
                navigate('/units', { 
                    state: { 
                        message: result.message || 'Единица измерения успешно удалена' 
                    } 
                });
            }
        } catch (error) {
            setError(error.message);
            setShowDeleteModal(false);
            
            setTimeout(() => setError(null), 5000);
        }
    };
    if (loading) {
        return (
            <Container className="text-center mt-5">
                <Spinner animation="border" />
            </Container>
        );
    }

    if (!unit) {
        return (
            <Container className="mt-5">
                <Alert variant="danger">Единица измерения не найдена</Alert>
            </Container>
        );
    }

    return (
        <Container className="mt-4">
            <h1 className="mb-4">Информация о единице измерения</h1>

            {error && <Alert variant="danger" dismissible onClose={() => setError(null)}>{error}</Alert>}
            {success && <Alert variant="success" dismissible onClose={() => setSuccess(null)}>{success}</Alert>}

            <div className="card p-4 mb-4">
                {isEditing ? (
                    <Form.Group>
                        <Form.Label>Название</Form.Label>
                        <div className="d-flex gap-2">
                            <Form.Control
                                type="text"
                                value={newName}
                                onChange={(e) => setNewName(e.target.value)}
                            />
                            <Button variant="success" onClick={handleEdit}>
                                Сохранить
                            </Button>
                            <Button variant="secondary" onClick={() => setIsEditing(false)}>
                                Отмена
                            </Button>
                        </div>
                    </Form.Group>
                ) : (
                    <div>
                        <h2>
                            {unit.name} 
                            <Badge bg={unit.state === 0 ? "success" : "secondary"} className="ms-3">
                                {unit.state === 0 ? "Активна" : "В архиве"}
                            </Badge>
                        </h2>
                    </div>
                )}
            </div>

            <div className="d-flex gap-3">
                <Button variant="warning" onClick={() => setIsEditing(true)}>
                    Изменить
                </Button>
                
                <Button 
                    variant={unit.state === 1 ? "success" : "secondary"} 
                    onClick={handleArchiveToggle}
                >
                    {unit.state === 1 ? "Сделать активной" : "В архив"}
                </Button>
                
                <Button variant="danger" onClick={() => setShowDeleteModal(true)}>
                    Удалить
                </Button>
            </div>

            <Modal show={showDeleteModal} onHide={() => setShowDeleteModal(false)}>
                <Modal.Header closeButton>
                    <Modal.Title>Подтверждение удаления</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    Вы уверены, что хотите удалить единицу измерения "{unit.name}"?
                    <br />
                    Это действие нельзя отменить.
                </Modal.Body>
                <Modal.Footer>
                    <Button variant="secondary" onClick={() => setShowDeleteModal(false)}>
                        Отмена
                    </Button>
                    <Button variant="danger" onClick={handleDelete}>
                        Удалить
                    </Button>
                </Modal.Footer>
            </Modal>
        </Container>
    );
}