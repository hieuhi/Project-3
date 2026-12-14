import { useEffect, useState } from "react";
import {
  Table, Button, Input, Space, Modal, Form, message,
  Popconfirm, Tag, Switch, Upload, Image, Empty
} from "antd";
import {
  PlusOutlined, EditOutlined, DeleteOutlined, ReloadOutlined,
  PictureOutlined, UploadOutlined
} from "@ant-design/icons";
import {
  getAll, create, update, remove,
  uploadFile, addSiteImage, deleteSiteImage
} from "../services/otherLocationService";
import { resolveImageUrl } from "../services/api";

function OtherLocationsPage() {
  const [data, setData] = useState([]);
  const [loading, setLoading] = useState(false);
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form] = Form.useForm();

  // Modal Images
  const [imageModalOpen, setImageModalOpen] = useState(false);
  const [imageSite, setImageSite] = useState(null);
  const [imageList, setImageList] = useState([]);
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
        name: editing.name,
        location: editing.location,
        description: editing.description,
        isActive: editing.isActive,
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
        message.success("Location updated");
      } else {
        await create(values);
        message.success("New location added");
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
      message.success("Location deleted");
      load();
    } catch (err) {
      message.error(err.message || "Failed to delete");
    }
  }

  // === IMAGE MANAGEMENT ===
  async function openImages(record) {
    setImageSite(record);
    setImageModalOpen(true);
    setImageList(record.images || []);
  }

  async function handleUpload(file) {
    setUploading(true);
    try {
      const res = await uploadFile(file);
      await addSiteImage(imageSite.id, {
        imageUrl: res.url,
        caption: file.name,
        isPrimary: imageList.length === 0,
      });
      message.success("Image uploaded successfully");
      
      const updated = await getAll();
      const updatedSite = updated.find(x => x.id === imageSite.id);
      setImageList(updatedSite?.images || []);
      load();
    } catch (err) {
      message.error(err.message || "Upload failed");
    } finally {
      setUploading(false);
    }
    return false;
  }

  async function handleDeleteImage(imageId) {
    try {
      await deleteSiteImage(imageId);
      message.success("Image deleted");
      const updated = await getAll();
      const updatedSite = updated.find(x => x.id === imageSite.id);
      setImageList(updatedSite?.images || []);
      load();
    } catch (err) {
      message.error("Failed to delete image");
    }
  }

  const stripHtml = (html) => {
    if (!html) return "";
    return html.replace(/<[^>]*>?/gm, '');
  };

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Location Name", dataIndex: "name" },
    { title: "Address", dataIndex: "location" },
    { 
      title: "Description", 
      dataIndex: "description", 
      ellipsis: true,
      render: (text) => stripHtml(text)
    },
    {
      title: "Status",
      dataIndex: "isActive",
      width: 120,
      render: (v) => (v ? <Tag color="green">Active</Tag> : <Tag color="red">Hidden</Tag>),
    },
    {
      title: "Actions",
      width: 280,
      render: (_, r) => (
        <Space>
          <Button icon={<PictureOutlined />} size="small" onClick={() => openImages(r)}>Images</Button>
          <Button icon={<EditOutlined />} size="small" onClick={() => openEdit(r)}>Edit</Button>
          <Popconfirm title="Delete this location?" onConfirm={() => handleDelete(r.id)} okText="Delete" cancelText="Cancel">
            <Button icon={<DeleteOutlined />} size="small" danger>Delete</Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">CONTENT MANAGEMENT</span>
          <h1>Other Heritage Locations</h1>
          <p>Manage cultural and historical locations outside main categories</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }}>
        <Button icon={<ReloadOutlined />} onClick={load}>Reload</Button>
        <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Add Location</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} pagination={{ pageSize: 10 }} scroll={{ x: "max-content" }} />

      {/* Add/Edit Modal */}
      <Modal 
        title={editing ? "Edit Location" : "Add New Location"} 
        open={modalOpen} 
        onCancel={() => setModalOpen(false)} 
        onOk={handleSubmit} 
        okText="Save" 
        cancelText="Cancel" 
        width={700} 
        destroyOnHidden
      >
        <Form form={form} layout="vertical">
          <Form.Item name="name" label="Location Name" rules={[{ required: true, message: "Enter name" }]}>
            <Input />
          </Form.Item>

          {!editing && (
            <Form.Item name="slug" label="Slug (lowercase a-z, numbers, -)" rules={[
              { required: true, message: "Enter slug" },
              { pattern: /^[a-z0-9-]+$/, message: "Only a-z, 0-9, and - allowed" }
            ]}>
              <Input placeholder="e.g., one-pillar-pagoda" />
            </Form.Item>
          )}

          <Form.Item name="location" label="Address" rules={[{ required: true, message: "Enter address" }]}>
            <Input />
          </Form.Item>

          <Form.Item name="description" label="Detailed Description (HTML allowed)" rules={[{ required: true, message: "Enter description" }]}>
            <Input.TextArea rows={5} placeholder="<p>Description content...</p>" />
          </Form.Item>

          {editing && (
            <Form.Item name="isActive" label="Active" valuePropName="checked">
              <Switch />
            </Form.Item>
          )}
        </Form>
      </Modal>

      {/* Image Management Modal */}
      <Modal 
        title={`Manage Images: ${imageSite?.name}`} 
        open={imageModalOpen} 
        onCancel={() => setImageModalOpen(false)} 
        footer={null} 
        width={700}
      >
        <div style={{ marginBottom: 16 }}>
          <Upload accept="image/*" showUploadList={false} beforeUpload={handleUpload} disabled={uploading}>
            <Button icon={<UploadOutlined />} loading={uploading}>Upload Image</Button>
          </Upload>
        </div>
        {imageList.length === 0 ? (
          <Empty description="No images yet" />
        ) : (
          <Space wrap size="middle">
            {imageList.map((img) => (
              <div key={img.id} style={{ border: img.isPrimary ? "2px solid #4f46e5" : "1px solid #e5e7eb", padding: 8, borderRadius: 8, position: "relative", background: "#fff" }}>
                <Image src={resolveImageUrl(img.imageUrl)} fallback="https://placehold.co/600x400?text=No+Image" width={150} height={100} style={{ objectFit: "cover", borderRadius: 4 }} />
                <div style={{ marginTop: 8, display: "flex", gap: 4, justifyContent: "center" }}>
                  <Popconfirm title="Delete this image?" onConfirm={() => handleDeleteImage(img.id)}>
                    <Button size="small" danger icon={<DeleteOutlined />} />
                  </Popconfirm>
                </div>
                {img.isPrimary && <Tag color="blue" style={{ position: "absolute", top: 12, right: 12 }}>Primary</Tag>}
              </div>
            ))}
          </Space>
        )}
      </Modal>
    </main>
  );
}

export default OtherLocationsPage;