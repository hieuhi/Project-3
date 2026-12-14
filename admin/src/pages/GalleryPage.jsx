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
      message.error(err.message || "Failed to load data");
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
        message.success("Image updated");
      } else {
        if (!values.imageUrl) {
          message.error("Please upload an image or enter a URL");
          return;
        }
        await create(values);
        message.success("New image added to gallery");
      }
      setModalOpen(false);
      load();
    } catch (err) {
      if (err?.errorFields) return;
      message.error(err.message || "Failed to save");
    }
  }

  async function handleDelete(id) {
    try {
      await remove(id);
      message.success("Image deleted from gallery");
      load();
    } catch (err) {
      message.error(err.message || "Failed to delete");
    }
  }

  async function handleUpload(file) {
    setUploading(true);
    try {
      const res = await uploadFile(file);
      form.setFieldsValue({ imageUrl: res.url });
      message.success("Image uploaded successfully");
    } catch (err) {
      message.error(err.message || "Upload failed");
    } finally {
      setUploading(false);
    }
    return false;
  }

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">MEDIA MANAGEMENT</span>
          <h1>Image Gallery</h1>
          <p>Manage general website images (Banners, events, landscapes...)</p>
        </div>
      </div>

      <Space style={{ marginBottom: 24 }}>
        <Button icon={<ReloadOutlined />} onClick={load}>Reload</Button>
        <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Add New Image</Button>
      </Space>

      {loading ? (
        <div>Loading data...</div>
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
                      <Tag color="red" style={{ position: "absolute", top: 10, left: 10 }}>Hidden</Tag>
                    )}
                  </div>
                }
                actions={[
                  <Button type="text" icon={<EditOutlined />} onClick={() => openEdit(item)} key="edit">Edit</Button>,
                  <Popconfirm title="Delete this image?" onConfirm={() => handleDelete(item.id)} key="delete" okText="Delete" cancelText="Cancel">
                    <Button type="text" danger icon={<DeleteOutlined />}>Delete</Button>
                  </Popconfirm>
                ]}
              >
                <Card.Meta
                  title={item.caption || "No caption"}
                  description={`Order: ${item.displayOrder}`}
                />
              </Card>
            </Col>
          ))}
        </Row>
      )}

      <Modal
        title={editing ? "Edit Image Info" : "Add New Image"}
        open={modalOpen}
        onCancel={() => setModalOpen(false)}
        onOk={handleSubmit}
        okText="Save"
        cancelText="Cancel"
        destroyOnHidden
      >
        <Form form={form} layout="vertical">
          {!editing && (
            <Form.Item label="Upload Image" required>
              <Space>
                <Form.Item name="imageUrl" noStyle>
                  <Input placeholder="Image URL (or upload next to it)" style={{ width: 300 }} />
                </Form.Item>
                <Upload accept="image/*" showUploadList={false} beforeUpload={handleUpload} disabled={uploading}>
                  <Button icon={<UploadOutlined />} loading={uploading}>Upload</Button>
                </Upload>
              </Space>
            </Form.Item>
          )}

          <Form.Item name="caption" label="Image Caption">
            <Input.TextArea rows={2} />
          </Form.Item>

          <Form.Item name="displayOrder" label="Display Order" extra="Leave blank to auto-increment by upload order">
            <InputNumber min={0} placeholder="Auto" style={{ width: "100%" }} />
          </Form.Item>

          {editing && (
            <Form.Item name="isActive" label="Visible" valuePropName="checked">
              <Switch />
            </Form.Item>
          )}
        </Form>
      </Modal>
    </main>
  );
}

export default GalleryPage;