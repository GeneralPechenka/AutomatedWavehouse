import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { Container, Alert, Button, Spinner, Table, Modal, Form } from 'react-bootstrap';
import DocumentHttpService from '../../Services/DocumentHttpService';

export default function EditIncomePage() {
    const { id } = useParams();
    const navigate = useNavigate();
    const [document, setDocument] = useState(null);
    const [loading, setLoading] = useState(true);
    const [saving, setSaving] = useState(false);
    const [error, setError] = useState(null);
    const [showDeleteResourceModal, setShowDeleteResourceModal] = useState(false);
    const [resourceToDelete, setResourceToDelete] = useState(null);

    const fetchDocument = async () => {
        try {
            setLoading(true);
            const data = await DocumentHttpService.getById(id);
            setDocument({
                ...data,
                resources: data.resources?.map(r => ({
                    ...r,
                    id: r.id || `temp-${crypto.randomUUID()}`
                })) || []
            });
            setError(null);
        } catch (err) {
            setError('Не удалось загрузить данные документа');
            console.error('Ошибка загрузки документа:', err);
        } finally {
            setLoading(false);
        }
    };

    useEffect(() => {
        fetchDocument();
    }, [id]);

    const handleSave = async () => {
        try {
            setSaving(true);
            const updatedDocument = {
                Id: document.id,
                Number: document.number,
                Date: document.date,
                Resources: document.resources.map(r => ({
                    Id: r.id.startsWith('temp-') ? null : r.id,
                    ResourceId: r.resourceId,
                    MeasureUnitId: r.measureUnitId,
                    Amount: r.amount
                }))
            };

            await DocumentHttpService.edit(updatedDocument);
            navigate('/incomes', {
                state: { message: 'Документ успешно обновлен' }
            });
        } catch (err) {
            setError(err.message || 'Ошибка при сохранении изменений');
        } finally {
            setSaving(false);
        }
    };

    const handleDeleteResource = (resource) => {
        setResourceToDelete(resource);
        setShowDeleteResourceModal(true);
    };

    const confirmDeleteResource = () => {
        setDocument(prev => ({
            ...prev,
            resources: prev.resources.filter(r => r.id !== resourceToDelete.id)
        }));
        setShowDeleteResourceModal(false);
        setResourceToDelete(null);
    };

    const handleAmountChange = (resourceId, value) => {
        if (value === '') {
            setDocument(prev => ({
                ...prev,
                resources: prev.resources.map(r =>
                    r.id === resourceId ? { ...r, amount: 0 } : r
                )
            }));
            return;
        }

        const numericValue = parseInt(value, 10);
        if (!isNaN(numericValue)) {
            setDocument(prev => ({
                ...prev,
                resources: prev.resources.map(r =>
                    r.id === resourceId ? {
                        ...r,
                        amount: Math.max(0, numericValue)
                    } : r
                )
            }));
        }
    };
    const formatDate = (date) => {
        try {
            if (typeof date === 'string') {
                return new Date(date).toLocaleDateString();
            }
            if (date instanceof Date) {
                return date.toLocaleDateString();
            }
            return 'Некорректная дата';
        } catch {
            return 'Некорректная дата';
        }
    };

    if (loading) {
        return (
            <Container className="text-center mt-5">
                <Spinner animation="border" />
            </Container>
        );
    }

    if (!document) {
        return (
            <Container className="mt-5">
                <Alert variant="danger">Документ не найден</Alert>
            </Container>
        );
    }

    return (
        <Container className="mt-4">
            <h1 className="mb-4">Редактирование документа поступления</h1>

            {error && (
                <Alert variant="danger" dismissible onClose={() => setError(null)}>
                    {error}
                </Alert>
            )}

            <div className="card p-4 mb-4">
                <Form.Group className="mb-3">
                    <Form.Label>Номер документа</Form.Label>
                    <Form.Control
                        type="text"
                        value={document.number || ''}
                        onChange={(e) => setDocument({ ...document, number: e.target.value })}
                    />
                </Form.Group>

                <Form.Group className="mb-3">
                    <Form.Label>Дата документа</Form.Label>
                    <Form.Control
                        type="date"
                        value={document.date ? new Date(document.date).toISOString().split('T')[0] : ''}
                        onChange={(e) => setDocument({ ...document, date: e.target.value })}
                    />
                </Form.Group>
            </div>

            <h3 className="mb-3">Ресурсы в документе</h3>

            <Table striped bordered hover responsive>
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Ресурс</th>
                        <th>Единица измерения</th>
                        <th>Количество</th>
                        <th>Действия</th>
                    </tr>
                </thead>
                <tbody>
                    {document.resources?.length > 0 ? (
                        document.resources.map((resource, index) => (
                            <tr key={resource.id}>
                                <td>{index + 1}</td>
                                <td>{resource.name}</td>
                                <td>{resource.unitName}</td>
                                <td>
                                    <Form.Control
                                        type="number"
                                        min="0"
                                        step="1"
                                        value={resource.amount || 0}
                                        onChange={(e) => {
                                            const value = e.target.value;
                                            
                                            if (value === '' || /^[0-9]+$/.test(value)) {
                                                handleAmountChange(resource.id, value);
                                            }
                                        }}
                                        onBlur={(e) => {
                                            
                                            if (e.target.value === '') {
                                                handleAmountChange(resource.id, '0');
                                            }
                                        }}
                                    />
                                </td>
                                <td>
                                    <Button
                                        variant="danger"
                                        size="sm"
                                        onClick={() => handleDeleteResource(resource)}
                                    >
                                        Удалить
                                    </Button>
                                </td>
                            </tr>
                        ))
                    ) : (
                        <tr>
                            <td colSpan={5} className="text-center">
                                Нет ресурсов в документе
                            </td>
                        </tr>
                    )}
                </tbody>
            </Table>

            <div className="d-flex gap-3 mt-4">
                <Button
                    variant="primary"
                    onClick={() => navigate('/incomes')}
                    disabled={saving}
                >
                    К списку документов
                </Button>
                <Button
                    variant="success"
                    onClick={handleSave}
                    disabled={saving}
                >
                    {saving ? 'Сохранение...' : 'Сохранить изменения'}
                </Button>
                <Button
                    variant="danger"
                    onClick={() => setShowDeleteModal(true)}
                    disabled={saving}
                >
                    Удалить документ
                </Button>
            </div>

            <Modal show={showDeleteResourceModal} onHide={() => setShowDeleteResourceModal(false)}>
                <Modal.Header closeButton>
                    <Modal.Title>Подтверждение удаления</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    Вы уверены, что хотите удалить ресурс "{resourceToDelete?.name}" из документа?
                </Modal.Body>
                <Modal.Footer>
                    <Button variant="secondary" onClick={() => setShowDeleteResourceModal(false)}>
                        Отмена
                    </Button>
                    <Button variant="danger" onClick={confirmDeleteResource}>
                        Удалить
                    </Button>
                </Modal.Footer>
            </Modal>
        </Container>
    );
}