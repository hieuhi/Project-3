import { useEffect, useState } from "react";
import {
  Row, Col, Card, Button, Space, Modal, Form, message,
  Popconfirm, Switch, Upload, Image, Input, InputNumber, Tag
} from "antd";
import {
  PlusOutlined, EditOutlined, DeleteOutlined, ReloadOutlined,
  UploadOutlined
} from "@ant-design/icons";
import {
  getAll, create, update, remove, uploadFile
} from "../services/galleryService";

function GalleryPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form] = Form.useForm();
  const [uploading, setUploading] = useState(false);

  async function load() {
    setLoading(true);
    try {
      const res = await getAll();
      setData(res || []);
    } catch (err) {
      message.error(err.message || "Tải dữ liệu thất bại");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    load();
  }, []);

  useEffect(() => {
    if (modalOpen && editing) {
      form.setFieldsValue({
        caption: editing.caption,
        displayOrder: editing.displayOrder,
        isActive: editing.isActive,
        imageUrl: editing.imageUrl,
      });
    }
  }, [modalOpen, editing, form]);

  function openCreate() {
    setEditing(null);
    form.resetFields();
    form.setFieldsValue({ isActive: true });
    setModalOpen(true);
  }

  function openEdit(record) {
    setEditing(record);
    setModalOpen(true);
  }

  async function handleSubmit() {
    try {
      const values = await form.validateFields();
      if (editing) {
        await update(editing.id, values);
        message.success("Đã cập nhật ảnh");
      } else {
        if (!values.imageUrl) {
          message.error("Vui lòng tải ảnh lên hoặc nhập URL");
          return;
        }
        await create(values);
        message.success("Đã thêm ảnh mới vào thư viện");
      }
      setModalOpen(false);
      load();
    } catch (err) {
      if (err?.errorFields) return;
      message.error(err.message || "Lưu thất bại");
    }
  }

  async function handleDelete(id) {
    try {
      await remove(id);
      message.success("Đã xóa ảnh khỏi thư viện");
      load();
    } catch (err) {
      message.error(err.message || "Xóa thất bại");
    }
  }

  async function handleUpload(file) {
    setUploading(true);
    try {
      const res = await uploadFile(file);
      form.setFieldsValue({ imageUrl: res.url });
      message.success("Tải ảnh lên thành công");
    } catch (err) {
      message.error(err.message || "Upload thất bại");
    } finally {
      setUploading(false);
    }
    return false;
  }

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">QUẢN LÝ HÌNH ẢNH</span>
          <h1>Thư viện ảnh (Gallery)</h1>
          <p>Quản lý hình ảnh chung của website (Banner, ảnh sự kiện, phong cảnh...)</p>
        </div>
      </div>

      <Space style={{ marginBottom: 24 }}>
        <Button icon={<ReloadOutlined />} onClick={load}>Tải lại</Button>
        <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Thêm Ảnh mới</Button>
      </Space>

      {loading ? (
        <div>Đang tải dữ liệu...</div>
      ) : (
        <Row gutter={[16, 16]}>
          {data.map((item) => (
            <Col xs={24} sm={12} md={8} lg={6} key={item.id}>
              <Card
                hoverable
                cover={
                  <div style={{ height: 200, overflow: "hidden", background: "#f0f0f0", position: "relative" }}>
                    <Image
                      alt={item.caption}
                      src={`https://heritagetrail-edcrd3cqeqbfgaff.indiasouthcentral-01.azurewebsites.net${item.imageUrl}`}
                      style={{ width: "100%", height: "100%", objectFit: "cover" }}
                      preview={{ src: `https://heritagetrail-edcrd3cqeqbfgaff.indiasouthcentral-01.azurewebsites.net${item.imageUrl}` }}
                    />
                    {!item.isActive && (
                      <Tag color="red" style={{ position: "absolute", top: 10, left: 10 }}>Đã ẩn</Tag>
                    )}
                  </div>
                }
                actions={[
                  <Button type="text" icon={<EditOutlined />} onClick={() => openEdit(item)} key="edit">Sửa</Button>,
                  <Popconfirm title="Xóa ảnh này?" onConfirm={() => handleDelete(item.id)} key="delete" okText="Xóa" cancelText="Hủy">
                    <Button type="text" danger icon={<DeleteOutlined />}>Xóa</Button>
                  </Popconfirm>
                ]}
              >
                <Card.Meta
                  title={item.caption || "Không có chú thích"}
                  description={`Thứ tự: ${item.displayOrder}`}
                />
              </Card>
            </Col>
          ))}
        </Row>
      )}

      <Modal
        title={editing ? "Sửa thông tin Ảnh" : "Thêm Ảnh mới"}
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        onOk={handleSubmit}
        okText="Lưu"
        cancelText="Hủy"
        destroyOnHidden
      >
        <Form form={form} layout="vertical">
          {!editing && (
            <Form.Item label="Tải ảnh lên" required>
              <Space>
                <Form.Item name="imageUrl" noStyle>
                  <Input placeholder="URL ảnh (hoặc tải lên bên cạnh)" style={{ width: 300 }} />
                </Form.Item>
                <Upload accept="image/*" showUploadList={false} beforeUpload={handleUpload} disabled={uploading}>
                  <Button icon={<UploadOutlined />} loading={uploading}>Tải lên</Button>
                </Upload>
              </Space>
            </Form.Item>
          )}

          <Form.Item name="caption" label="Chú thích ảnh">
            <Input.TextArea rows={2} />
          </Form.Item>

          <Form.Item name="displayOrder" label="Thứ tự hiển thị" extra="Bỏ trống để tự động tăng theo thứ tự upload">
            <InputNumber min={0} placeholder="Tự động" style={{ width: "100%" }} />
          </Form.Item>

          {editing && (
            <Form.Item name="isActive" label="Đang hiển thị" valuePropName="checked">
              <Switch />
            </Form.Item>
          )}
        </Form>
      </Modal>
    </main>
  );
}

export default GalleryPage;