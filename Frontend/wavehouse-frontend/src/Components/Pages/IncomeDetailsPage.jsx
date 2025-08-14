import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { Container, Alert, Button, Spinner, Table, Modal } from 'react-bootstrap';
import DocumentHttpService from '../../Services/DocumentHttpService';

export default function IncomeDetailsPage() {
    const { id } = useParams();
    const navigate = useNavigate();
    const [document, setDocument] = useState(null);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    const [showDeleteModal, setShowDeleteModal] = useState(false);

    const handleDelete = async () => {
        try {
            await DocumentHttpService.delete(id);
            navigate('/incomes', { 
                state: { message: 'Документ успешно удален' } 
            });
        } catch (err) {
            setError(err.response?.data?.message || 'Ошибка при удалении');
            setShowDeleteModal(false);
        }
    };

    const fetchDocument = async () => {
        try {
            setLoading(true);
            const data = await DocumentHttpService.getById(id);
            setDocument(data);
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

    const formatDate = (date) => {
        try {
            if (typeof date === 'string') {
                return new Date(date).toLocaleDateString();
            }
            if (date instanceof Date) {
                return date.toLocaleDateString();
            }
            if (date && date.year && date.month && date.day) {
                return new Date(date.year, date.month - 1, date.day).toLocaleDateString();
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
            <h1 className="mb-4">Документ поступления</h1>

            {error && (
                <Alert variant="danger" dismissible onClose={() => setError(null)}>
                    {error}
                </Alert>
            )}

            <div className="card p-4 mb-4">
                <div>
                    <h2>
                        Документ №{document.number}
                    </h2>
                    <p className="fs-5 mt-3">
                        <strong>Дата создания:</strong> {formatDate(document.date)}
                    </p>
                </div>
            </div>

            <h3 className="mb-3">Ресурсы в документе</h3>
            
            <Table striped bordered hover responsive>
                <thead>
                    <tr>
                        <th>#</th>
                        <th>Ресурс</th>
                        <th>Единица измерения</th>
                        <th>Количество</th>
                    </tr>
                </thead>
                <tbody>
                    {document.resources?.length > 0 ? (
                        document.resources.map((resource, index) => (
                            <tr key={resource.id}>
                                <td>{index + 1}</td>
                                <td>{resource.name}</td>
                                <td>{resource.unitName}</td>
                                <td>{resource.amount}</td>
                            </tr>
                        ))
                    ) : (
                        <tr>
                            <td colSpan={3} className="text-center">
                                Нет ресурсов в документе
                            </td>
                        </tr>
                    )}
                </tbody>
            </Table>

            <div className="d-flex gap-3 mt-4">
                <Button variant="primary" onClick={() => navigate('/incomes')}>
                    К списку документов
                </Button>
                <Button 
                    variant="warning" 
                    onClick={() => navigate(`/incomes/edit/${id}`)}
                >
                    Редактировать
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
                    Вы уверены, что хотите удалить документ № "{document.number}"?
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