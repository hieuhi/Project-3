import { useEffect, useState } from "react";
import {
  Table, Button, Input, Select, Space, Modal, Form, message,
  Popconfirm, Tag, Switch, Upload, Image, Empty
} from "antd";
import {
  PlusOutlined, EditOutlined, DeleteOutlined, ReloadOutlined,
  PictureOutlined, UploadOutlined, StarOutlined
} from "@ant-design/icons";
import {
  getPaged, getById, create, update, remove,
  uploadFile, addSiteImage, deleteSiteImage, setPrimaryImage
} from "../services/heritageSiteService";
import { getActive as getCategories } from "../services/categoryService";
import { resolveImageUrl } from "../services/api";

function HeritageSitesPage() {
  const [data, setData] = useState([]);
  const [total, setTotal] = useState(0);
  const [page, setPage] = useState(1);
  const [pageSize, setPageSize] = useState(10);
  const [search, setSearch] = useState("");
  const [categoryId, setCategoryId] = useState(null);
  const [loading, setLoading] = useState(false);
  const [categories, setCategories] = useState([]);
  
  // Modal Site
  const [modalOpen, setModalOpen] = useState(false);
  const [editing, setEditing] = useState(null);
  const [form] = Form.useForm();

  // Modal Images
  const [imageModalOpen, setImageModalOpen] = useState(false);
  const [imageSite, setImageSite] = useState(null);
  const [imageList, setImageList] = useState([]);
  const [urlInput, setUrlInput] = useState('');
  const [addingByUrl, setAddingByUrl] = useState(false);
  const [uploading, setUploading] = useState(false);

  async function load() {
    setLoading(true);
    try {
      const res = await getPaged(page, pageSize, search, categoryId);
      setData(res.items || []);
      setTotal(res.totalCount || 0);
    } catch (err) {
      message.error(err.message || "Tải dữ liệu thất bại");
    } finally {
      setLoading(false);
    }
  }

  useEffect(() => {
    getCategories().then(setCategories).catch(() => {});
  }, []);

  useEffect(() => {
    load();
    // eslint-disable-next-line
  }, [page, pageSize, categoryId]);

  function handleSearch() {
    setPage(1);
    load();
  }

  // === SITE CRUD ===
  function openCreate() {
    setEditing(null);
    form.resetFields();
    form.setFieldsValue({ categoryId: categories[0]?.id, isFeatured: false, isActive: true });
    setModalOpen(true);
  }

  async function openEdit(record) {
    try {
      const detail = await getById(record.id);
      setEditing(detail);
      form.setFieldsValue({
        categoryId: detail.categoryId,
        name: detail.name,
        location: detail.location,
        shortDescription: detail.shortDescription,
        historicalBackground: detail.historicalBackground,
        architectureAndSignificance: detail.architectureAndSignificance,
        isFeatured: detail.isFeatured,
        isActive: detail.isActive,
      });
      setModalOpen(true);
    } catch (err) {
      message.error("Không tải được chi tiết");
    }
  }

  async function handleSubmit() {
    try {
      const values = await form.validateFields();
      if (editing) {
        await update(editing.id, { ...values, isActive: values.isActive ?? true });
        message.success("Đã cập nhật Heritage Site");
      } else {
        await create(values);
        message.success("Đã tạo Heritage Site");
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
      message.success("Đã xóa");
      load();
    } catch (err) {
      message.error(err.message || "Xóa thất bại");
    }
  }

  // === IMAGE MANAGEMENT ===
  async function openImages(record) {
    setImageSite(record);
    setImageModalOpen(true);
    await loadImages(record.id);
  }

  async function loadImages(siteId) {
    try {
      const detail = await getById(siteId);
      setImageList(detail.images || []);
    } catch (err) {
      message.error("Không tải được danh sách ảnh");
    }
  }

  async function handleUpload(file) {
    setUploading(true);
    try {
      const res = await uploadFile(file);
      await addSiteImage(imageSite.id, {
        imageUrl: res.url,
        caption: file.name,
        isPrimary: imageList.length === 0,
        displayOrder: imageList.length
      });
      message.success("Tải ảnh lên thành công");
      await loadImages(imageSite.id);
      load();
    } catch (err) {
      console.error("CHI TIẾT LỖI UPLOAD:", err);
      message.error(err.message || "Upload thất bại");
    } finally {
      setUploading(false);
    }
    return false;
  }

  async function handleAddByUrl() {
    if (!urlInput.trim()) return;
    setAddingByUrl(true);
    try {
      await addSiteImage(imageSite.id, {
        imageUrl: urlInput.trim(),
        caption: '',
        isPrimary: imageList.length === 0,
        displayOrder: imageList.length
      });
      message.success('Đã thêm ảnh từ URL');
      setUrlInput('');
      await loadImages(imageSite.id);
      load();
    } catch (err) {
      message.error(err.message || 'Thêm thất bại');
    } finally {
      setAddingByUrl(false);
    }
  }
  async function handleDeleteImage(imageId) {
    try {
      await deleteSiteImage(imageId);
      message.success("Đã xóa ảnh");
      await loadImages(imageSite.id);
      load();
    } catch (err) {
      message.error("Xóa ảnh thất bại");
    }
  }

  async function handleSetPrimary(imageId) {
    try {
      await setPrimaryImage(imageId);
      message.success("Đã đặt làm ảnh đại diện");
      await loadImages(imageSite.id);
      load();
    } catch (err) {
      message.error("Lỗi khi đặt ảnh đại diện");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Tên", dataIndex: "name" },
    { title: "Danh mục", dataIndex: "categoryName", width: 130 },
    { title: "Featured", dataIndex: "isFeatured", width: 100, render: (v) => (v ? <Tag color="gold">Featured</Tag> : null) },
    {
      title: "Hành động",
      width: 280,
      render: (_, r) => (
        <Space>
          <Button icon={<PictureOutlined />} size="small" onClick={() => openImages(r)}>Ảnh</Button>
          <Button icon={<EditOutlined />} size="small" onClick={() => openEdit(r)}>Sửa</Button>
          <Popconfirm title="Xóa Heritage Site này?" onConfirm={() => handleDelete(r.id)} okText="Xóa" cancelText="Hủy">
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
          <h1>Heritage Sites</h1>
          <p>Quản lý danh sách di sản văn hóa lịch sử</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }} wrap>
        <Input.Search placeholder="Tìm theo tên, địa điểm..." value={search} onChange={(e) => setSearch(e.target.value)} onSearch={handleSearch} style={{ width: 280 }} allowClear />
        <Select placeholder="Lọc theo danh mục" value={categoryId} onChange={(v) => { setCategoryId(v); setPage(1); }} style={{ width: 180 }} allowClear options={categories.map((c) => ({ label: c.name, value: c.id }))} />
        <Button icon={<ReloadOutlined />} onClick={load}>Tải lại</Button>
        <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Thêm Heritage Site</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} pagination={{ current: page, pageSize: pageSize, total: total, showSizeChanger: true, onChange: (p, ps) => { setPage(p); setPageSize(ps); } }} />

      {/* Modal Thêm/Sửa Site */}
      <Modal title={editing ? "Sửa Heritage Site" : "Thêm Heritage Site"} open={modalOpen} onCancel={() => setModalOpen(false)} onOk={handleSubmit} okText="Lưu" cancelText="Hủy" width={800} destroyOnHidden>
        <Form form={form} layout="vertical">
          <Form.Item name="categoryId" label="Danh mục" rules={[{ required: true, message: "Chọn danh mục" }]}>
            <Select options={categories.map((c) => ({ label: c.name, value: c.id }))} />
          </Form.Item>
          <Form.Item name="name" label="Tên di sản" rules={[{ required: true, message: "Nhập tên" }]}><Input /></Form.Item>
          {!editing && (
            <Form.Item name="slug" label="Slug (chữ thường a-z, số, dấu -)" rules={[{ required: true, message: "Nhập slug" }, { pattern: /^[a-z0-9-]+$/, message: "Chỉ a-z, 0-9, dấu -" }]}>
              <Input placeholder="VD: hoang-thanh-thang-long" />
            </Form.Item>
          )}
          <Form.Item name="location" label="Địa điểm" rules={[{ required: true, message: "Nhập địa điểm" }]}><Input /></Form.Item>
          <Form.Item name="shortDescription" label="Mô tả ngắn"><Input.TextArea rows={2} maxLength={500} showCount /></Form.Item>
          <Form.Item name="historicalBackground" label="Bối cảnh lịch sử (HTML cho phép)" rules={[{ required: true, message: "Nhập nội dung" }]}><Input.TextArea rows={4} placeholder="<p>Nội dung...</p>" /></Form.Item>
          <Form.Item name="architectureAndSignificance" label="Kiến trúc & Ý nghĩa (HTML)" rules={[{ required: true, message: "Nhập nội dung" }]}><Input.TextArea rows={4} /></Form.Item>
          <Form.Item name="isFeatured" label="Featured (nổi bật)" valuePropName="checked"><Switch /></Form.Item>
          {editing && <Form.Item name="isActive" label="Đang hoạt động" valuePropName="checked"><Switch /></Form.Item>}
        </Form>
      </Modal>

      {/* Modal Quản lý Ảnh */}
      <Modal title={`Quản lý ảnh: ${imageSite?.name}`} open={imageModalOpen} onCancel={() => setImageModalOpen(false)} footer={null} width={700}>
        <div style={{ marginBottom: 12 }}>
          <Upload accept="image/*" showUploadList={false} beforeUpload={handleUpload} disabled={uploading}>
            <Button icon={<UploadOutlined />} loading={uploading}>Tải ảnh lên</Button>
          </Upload>
        </div>
        <div style={{ marginBottom: 16, display: 'flex', gap: 8 }}>
          <Input
            placeholder="Hoặc dán URL ảnh (https://...)"
            value={urlInput}
            onChange={(e) => setUrlInput(e.target.value)}
            onPressEnter={handleAddByUrl}
            style={{ flex: 1 }}
            allowClear
          />
          <Button
            type="primary"
            onClick={handleAddByUrl}
            loading={addingByUrl}
            disabled={!urlInput.trim()}
          >
            Thêm từ URL
          </Button>
        </div>
        {imageList.length === 0 ? (
          <Empty description="Chưa có ảnh nào" />
        ) : (
          <Space wrap size="middle">
            {imageList.map((img) => (
              <div key={img.id} style={{ border: img.isPrimary ? "2px solid #4f46e5" : "1px solid #e5e7eb", padding: 8, borderRadius: 8, position: "relative", background: "#fff" }}>
                <Image src={resolveImageUrl(img.imageUrl)} fallback="https://placehold.co/600x400?text=No+Image" width={150} height={100} style={{ objectFit: "cover", borderRadius: 4 }} />
                <div style={{ marginTop: 8, display: "flex", gap: 4, justifyContent: "center" }}>
                  {!img.isPrimary && <Button size="small" icon={<StarOutlined />} onClick={() => handleSetPrimary(img.id)} title="Đặt làm ảnh đại diện" />}
                  <Popconfirm title="Xóa ảnh này?" onConfirm={() => handleDeleteImage(img.id)}><Button size="small" danger icon={<DeleteOutlined />} /></Popconfirm>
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

export default HeritageSitesPage;