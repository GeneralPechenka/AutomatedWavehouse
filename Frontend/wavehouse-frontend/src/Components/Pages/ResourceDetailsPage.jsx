import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { Container, Alert, Button, Spinner, Form, Modal, Badge } from 'react-bootstrap';
import ResourceHttpService from '../../Services/ResourceHttpService';

export default function ResourceDetailsPage() {
    const { id } = useParams();
    const navigate = useNavigate();
    const [resource, setResource] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [success, setSuccess] = useState(null);
    const [isEditing, setIsEditing] = useState(false);
    const [editData, setEditData] = useState({
        name: '',
        unitId: '',
        amount: 0
    });
    const [showDeleteModal, setShowDeleteModal] = useState(false);

    const fetchResource = async () => {
        try {
            const data = await ResourceHttpService.getById(id);
            setResource(data);
            setEditData({
                name: data.name,
                unitId: data.unitId,
                amount: data.amount
            });
            setError(null);
        } catch (err) {
            setError('Не удалось загрузить данные ресурса');
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchResource();
    }, [id]);

    const handleEdit = () => {
        navigate(`/resources/edit/${id}`);
    };

    const handleArchiveToggle = async () => {
        try {
            setLoading(true);
            const action = resource.state === 1 ? 'to-active' : 'to-archive';
            await ResourceHttpService.toggleArchive(id, action);
            
            await fetchResource();
            
            setSuccess(resource.state === 1 
                ? 'Ресурс активирован' 
                : 'Ресурс архивирован');
            setTimeout(() => setSuccess(null), 3000);
        } catch (err) {
            setError(err.response?.data?.message || 'Ошибка при изменении статуса');
        } finally {
            setLoading(false);
        }
    };

    const handleDelete = async () => {
        try {
            await ResourceHttpService.delete(id);
            navigate('/resources', { 
                state: { message: 'Ресурс успешно удален' } 
            });
        } catch (err) {
            setError(err.response?.data?.message || 'Ошибка при удалении');
            setShowDeleteModal(false);
        }
    };

    if (loading) {
        return (
            <Container className="text-center mt-5">
                <Spinner animation="border" />
            </Container>
        );
    }

    if (!resource) {
        return (
            <Container className="mt-5">
                <Alert variant="danger">Ресурс не найден</Alert>
            </Container>
        );
    }

    return (
        <Container className="mt-4">
            <h1 className="mb-4">Информация о ресурсе</h1>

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

            <div className="card p-4 mb-4">
                {isEditing ? (
                    <>
                        <Form.Group className="mb-3">
                            <Form.Label>Название</Form.Label>
                            <Form.Control
                                type="text"
                                value={editData.name}
                                onChange={(e) => setEditData({
                                    ...editData,
                                    name: e.target.value
                                })}
                            />
                        </Form.Group>
                        
                        <Form.Group className="mb-3">
                            <Form.Label>Количество</Form.Label>
                            <Form.Control
                                type="number"
                                min="0"
                                value={editData.amount}
                                onChange={(e) => setEditData({
                                    ...editData,
                                    amount: Math.max(0, parseInt(e.target.value) || 0)
                                })}
                            />
                        </Form.Group>
                        
                        <div className="d-flex gap-2">
                            <Button variant="success" onClick={handleEdit}>
                                Сохранить
                            </Button>
                            <Button variant="secondary" onClick={() => setIsEditing(false)}>
                                Отмена
                            </Button>
                        </div>
                    </>
                ) : (
                    <div>
                        <h2>
                            {resource.name} 
                            <Badge bg={resource.state === 0 ? "success" : "secondary"} className="ms-3">
                                {resource.state === 0 ? "Активен" : "В архиве"}
                            </Badge>
                        </h2>
                        <p className="fs-5 mt-3">
                            <strong>Единица измерения:</strong> {resource.unitName}
                        </p>
                        <p className="fs-5">
                            <strong>Количество:</strong> {resource.amount > 0 ? resource.amount : 0}
                        </p>
                    </div>
                )}
            </div>

            <div className="d-flex gap-3">
                <Button variant="warning" onClick={() => navigate(`/resources/edit/${id}`)}>
                    Изменить
                </Button>
                
                <Button 
                    variant={resource.state === 1 ? "success" : "secondary"} 
                    onClick={handleArchiveToggle}
                    disabled={loading}
                >
                    {loading ? (
                        <Spinner as="span" size="sm" animation="border" />
                    ) : (
                        resource.state === 1 ? "Активировать" : "В архив"
                    )}
                </Button>
                
                <Button 
                    variant="danger" 
                    onClick={() => setShowDeleteModal(true)}
                    disabled={loading}
                >
                    Удалить
                </Button>
            </div>

            <Modal show={showDeleteModal} onHide={() => setShowDeleteModal(false)}>
                <Modal.Header closeButton>
                    <Modal.Title>Подтверждение удаления</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    Вы уверены, что хотите удалить ресурс "{resource.name}"?
                    <br />
                    Это действие нельзя отменить.
                </Modal.Body>
                <Modal.Footer>
                    <Button variant="secondary" onClick={() => setShowDeleteModal(false)}>
                        Отмена
                    </Button>
                    <Button variant="danger" onClick={handleDelete} disabled={loading}>
                        {loading ? 'Удаление...' : 'Удалить'}
                    </Button>
                </Modal.Footer>
            </Modal>
        </Container>
    );
}