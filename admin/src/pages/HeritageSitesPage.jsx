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
      message.error(err.message || "Failed to load data");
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
      message.error("Failed to load details");
    }
  }

  async function handleSubmit() {
    try {
      const values = await form.validateFields();
      if (editing) {
        await update(editing.id, { ...values, isActive: values.isActive ?? true });
        message.success("Heritage Site updated");
      } else {
        await create(values);
        message.success("Heritage Site created");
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
      message.success("Deleted");
      load();
    } catch (err) {
      message.error(err.message || "Failed to delete");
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
      message.error("Failed to load image list");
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
      message.success("Image uploaded successfully");
      await loadImages(imageSite.id);
      load();
    } catch (err) {
      console.error("UPLOAD ERROR DETAILS:", err);
      message.error(err.message || "Upload failed");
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
      message.success('Image added from URL');
      setUrlInput('');
      await loadImages(imageSite.id);
      load();
    } catch (err) {
      message.error(err.message || 'Failed to add image');
    } finally {
      setAddingByUrl(false);
    }
  }
  async function handleDeleteImage(imageId) {
    try {
      await deleteSiteImage(imageId);
      message.success("Image deleted");
      await loadImages(imageSite.id);
      load();
    } catch (err) {
      message.error("Failed to delete image");
    }
  }

  async function handleSetPrimary(imageId) {
    try {
      await setPrimaryImage(imageId);
      message.success("Set as primary image");
      await loadImages(imageSite.id);
      load();
    } catch (err) {
      message.error("Failed to set primary image");
    }
  }

  const columns = [
    { title: "ID", dataIndex: "id", width: 60 },
    { title: "Name", dataIndex: "name" },
    { title: "Category", dataIndex: "categoryName", width: 130 },
    { title: "Featured", dataIndex: "isFeatured", width: 100, render: (v) => (v ? <Tag color="gold">Featured</Tag> : null) },
    {
      title: "Actions",
      width: 280,
      render: (_, r) => (
        <Space>
          <Button icon={<PictureOutlined />} size="small" onClick={() => openImages(r)}>Images</Button>
          <Button icon={<EditOutlined />} size="small" onClick={() => openEdit(r)}>Edit</Button>
          <Popconfirm title="Delete this Heritage Site?" onConfirm={() => handleDelete(r.id)} okText="Delete" cancelText="Cancel">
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
          <h1>Heritage Sites</h1>
          <p>Manage historical and cultural heritage sites</p>
        </div>
      </div>

      <Space style={{ marginBottom: 16 }} wrap>
        <Input.Search placeholder="Search by name, location..." value={search} onChange={(e) => setSearch(e.target.value)} onSearch={handleSearch} style={{ width: 280 }} allowClear />
        <Select placeholder="Filter by category" value={categoryId} onChange={(v) => { setCategoryId(v); setPage(1); }} style={{ width: 180 }} allowClear options={categories.map((c) => ({ label: c.name, value: c.id }))} />
        <Button icon={<ReloadOutlined />} onClick={load}>Reload</Button>
        <Button type="primary" icon={<PlusOutlined />} onClick={openCreate}>Add Heritage Site</Button>
      </Space>

      <Table rowKey="id" loading={loading} columns={columns} dataSource={data} scroll={{ x: "max-content" }} pagination={{ current: page, pageSize: pageSize, total: total, showSizeChanger: true, onChange: (p, ps) => { setPage(p); setPageSize(ps); } }} />

      {/* Add/Edit Site Modal */}
      <Modal title={editing ? "Edit Heritage Site" : "Add Heritage Site"} open={modalOpen} onCancel={() => setModalOpen(false)} onOk={handleSubmit} okText="Save" cancelText="Cancel" width={800} destroyOnHidden>
        <Form form={form} layout="vertical">
          <Form.Item name="categoryId" label="Category" rules={[{ required: true, message: "Select a category" }]}>
            <Select options={categories.map((c) => ({ label: c.name, value: c.id }))} />
          </Form.Item>
          <Form.Item name="name" label="Site Name" rules={[{ required: true, message: "Enter name" }]}><Input /></Form.Item>
          {!editing && (
            <Form.Item name="slug" label="Slug (lowercase a-z, numbers, -)" rules={[{ required: true, message: "Enter slug" }, { pattern: /^[a-z0-9-]+$/, message: "Only a-z, 0-9, and - allowed" }]}>
              <Input placeholder="e.g., thang-long-imperial-citadel" />
            </Form.Item>
          )}
          <Form.Item name="location" label="Location" rules={[{ required: true, message: "Enter location" }]}><Input /></Form.Item>
          <Form.Item name="shortDescription" label="Short Description"><Input.TextArea rows={2} maxLength={500} showCount /></Form.Item>
          <Form.Item name="historicalBackground" label="Historical Background (HTML allowed)" rules={[{ required: true, message: "Enter content" }]}><Input.TextArea rows={4} placeholder="<p>Content...</p>" /></Form.Item>
          <Form.Item name="architectureAndSignificance" label="Architecture & Significance (HTML)" rules={[{ required: true, message: "Enter content" }]}><Input.TextArea rows={4} /></Form.Item>
          <Form.Item name="isFeatured" label="Featured" valuePropName="checked"><Switch /></Form.Item>
          {editing && <Form.Item name="isActive" label="Active" valuePropName="checked"><Switch /></Form.Item>}
        </Form>
      </Modal>

      {/* Image Management Modal */}
      <Modal title={`Manage Images: ${imageSite?.name}`} open={imageModalOpen} onCancel={() => setImageModalOpen(false)} footer={null} width={700}>
        <div style={{ marginBottom: 12 }}>
          <Upload accept="image/*" showUploadList={false} beforeUpload={handleUpload} disabled={uploading}>
            <Button icon={<UploadOutlined />} loading={uploading}>Upload Image</Button>
          </Upload>
        </div>
        <div style={{ marginBottom: 16, display: 'flex', gap: 8 }}>
          <Input
            placeholder="Or paste image URL (https://...)"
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
            Add from URL
          </Button>
        </div>
        {imageList.length === 0 ? (
          <Empty description="No images yet" />
        ) : (
          <Space wrap size="middle">
            {imageList.map((img) => (
              <div key={img.id} style={{ border: img.isPrimary ? "2px solid #4f46e5" : "1px solid #e5e7eb", padding: 8, borderRadius: 8, position: "relative", background: "#fff" }}>
                <Image src={resolveImageUrl(img.imageUrl)} fallback="https://placehold.co/600x400?text=No+Image" width={150} height={100} style={{ objectFit: "cover", borderRadius: 4 }} />
                <div style={{ marginTop: 8, display: "flex", gap: 4, justifyContent: "center" }}>
                  {!img.isPrimary && <Button size="small" icon={<StarOutlined />} onClick={() => handleSetPrimary(img.id)} title="Set as primary image" />}
                  <Popconfirm title="Delete this image?" onConfirm={() => handleDeleteImage(img.id)}><Button size="small" danger icon={<DeleteOutlined />} /></Popconfirm>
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

export default HeritageSitesPage;