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
        message.success("Đã cập nhật địa điểm");
      } else {
        await create(values);
        message.success("Đã thêm địa điểm mới");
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
      message.success("Đã xóa địa điểm");
      load();
    } catch (err) {
      message.error(err.message || "Xóa thất bại");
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
      message.success("Tải ảnh lên thành công");
      
      const updated = await getAll();
      const updatedSite = updated.find(x => x.id === imageSite.id);
      setImageList(updatedSite?.images || []);
      load();
    } catch (err) {
      message.error(err.message || "Upload thất bại");
    } finally {
      setUploading(false);
    }
    return false;
  }

  async function handleDeleteImage(imageId) {
    try {
      await deleteSiteImage(imageId);
      message.success("Đã xóa ảnh");
      const updated = await getAll();
      const updatedSite = updated.find(x => x.id === imageSite.id);
      setImageList(updatedSite?.images || []);
      load();
    } catch (err) {
      message.error("Xóa ảnh thất bại");
    }
  }

  const stripHtml = (html) => {
    if (!html) return "";
    return html.replace(/<[^>]*>?/gm, '');
  };

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Tên địa điểm", dataIndex: "name" },
    { title: "Địa chỉ", dataIndex: "location" },
    { 
      title: "Mô tả", 
      dataIndex: "description", 
      ellipsis: true,
      render: (text) => stripHtml(text)
    },
    {
      title: "Trạng thái",
      dataIndex: "isActive",
      width: 120,
      render: (v) => (v ? <Tag color="green">Hoạt động</Tag> : <Tag color="red">Đã ẩn</Tag>),
    },
    {
      title: "Hành động",
      width: 280,
      render: (_, r) => (
        <Space>
          <Button icon={<PictureOutlined />} size="small" onClick={() => openImages(r)}>Ảnh</Button>
          <Button icon={<EditOutlined />} size="small" onClick={() => openEdit(r)}>Sửa</Button>
          <Popconfirm title="Xóa địa điểm này?" onConfirm={() => handleDelete(r.id)} okText="Xóa" cancelText="Hủy">
            <Button icon={<DeleteOutlined />} size="small" danger>Xóa</Button>
          </Popconfirm>
        </Space>
      ),
    },
  ];

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">QUẢN LÝ NỘI DUNG</span>
          <h1>Địa điểm Di sản Khác</h1>
          <p>Quản lý các địa điểm văn hóa, lịch sử không thuộc danh mục chính</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }}>
        <Button icon={<ReloadOutlined />} onClick={load}>Tải lại</Button>
        <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Thêm Địa điểm</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} pagination={{ pageSize: 10 }} />

      {/* Modal Thêm/Sửa */}
      <Modal 
        title={editing ? "Sửa Địa điểm" : "Thêm Địa điểm mới"} 
        open={modalOpen} 
        onCancel={() => setModalOpen(false)} 
        onOk={handleSubmit} 
        okText="Lưu" 
        cancelText="Hủy" 
        width={700} 
        destroyOnHidden
      >
        <Form form={form} layout="vertical">
          <Form.Item name="name" label="Tên địa điểm" rules={[{ required: true, message: "Nhập tên" }]}>
            <Input />
          </Form.Item>

          {!editing && (
            <Form.Item name="slug" label="Slug (chữ thường a-z, số, dấu -)" rules={[
              { required: true, message: "Nhập slug" },
              { pattern: /^[a-z0-9-]+$/, message: "Chỉ a-z, 0-9, dấu -" }
            ]}>
              <Input placeholder="VD: chua-mot-cot" />
            </Form.Item>
          )}

          <Form.Item name="location" label="Địa chỉ" rules={[{ required: true, message: "Nhập địa chỉ" }]}>
            <Input />
          </Form.Item>

          <Form.Item name="description" label="Mô tả chi tiết (HTML cho phép)" rules={[{ required: true, message: "Nhập mô tả" }]}>
            <Input.TextArea rows={5} placeholder="<p>Nội dung mô tả...</p>" />
          </Form.Item>

          {editing && (
            <Form.Item name="isActive" label="Đang hoạt động" valuePropName="checked">
              <Switch />
            </Form.Item>
          )}
        </Form>
      </Modal>

      {/* Modal Quản lý Ảnh */}
      <Modal 
        title={`Quản lý ảnh: ${imageSite?.name}`} 
        open={imageModalOpen} 
        onCancel={() => setImageModalOpen(false)} 
        footer={null} 
        width={700}
      >
        <div style={{ marginBottom: 16 }}>
          <Upload accept="image/*" showUploadList={false} beforeUpload={handleUpload} disabled={uploading}>
            <Button icon={<UploadOutlined />} loading={uploading}>Tải ảnh lên</Button>
          </Upload>
        </div>
        {imageList.length === 0 ? (
          <Empty description="Chưa có ảnh nào" />
        ) : (
          <Space wrap size="middle">
            {imageList.map((img) => (
              <div key={img.id} style={{ border: img.isPrimary ? "2px solid #4f46e5" : "1px solid #e5e7eb", padding: 8, borderRadius: 8, position: "relative", background: "#fff" }}>
                <Image src={resolveImageUrl(img.imageUrl)} fallback="https://placehold.co/600x400?text=No+Image" width={150} height={100} style={{ objectFit: "cover", borderRadius: 4 }} />
                <div style={{ marginTop: 8, display: "flex", gap: 4, justifyContent: "center" }}>
                  <Popconfirm title="Xóa ảnh này?" onConfirm={() => handleDeleteImage(img.id)}>
                    <Button size="small" danger icon={<DeleteOutlined />} />
                  </Popconfirm>
                </div>
                {img.isPrimary && <Tag color="blue" style={{ position: "absolute", top: 12, right: 12 }}>Đại diện</Tag>}
              </div>
            ))}
          </Space>
        )}
      </Modal>
    </main>
  );
}

export default OtherLocationsPage;