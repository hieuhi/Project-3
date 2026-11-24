import { useEffect, useState } from "react";
import { Form, Input, Button, message, Card } from "antd";
import { SaveOutlined } from "@ant-design/icons";
import { getContactUs, updateContactUs } from "../services/contentService";

function ContactUsPage() {
  const [form] = Form.useForm();
  const [loading, setLoading] = useState(false);

  async function load() {
    try {
      const res = await getContactUs();
      if (res) form.setFieldsValue(res);
    } catch (err) {
      message.error(err.message || "Tải dữ liệu thất bại");
    }
  }

  useEffect(() => {
    load();
  }, []);

  async function onFinish(values) {
    setLoading(true);
    try {
      await updateContactUs(values);
      message.success("Đã cập nhật thông tin liên hệ");
      load();
    } catch (err) {
      message.error(err.message || "Lưu thất bại");
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">QUẢN LÝ NỘI DUNG</span>
          <h1>Trang Contact Us</h1>
          <p>Chỉnh sửa thông tin liên hệ hiển thị trên website</p>
        </div>
      </div>

      <Card style={{ maxWidth: 800 }}>
        <Form form={form} layout="vertical" onFinish={onFinish}>
          <Form.Item name="address" label="Địa chỉ" rules={[{ required: true, message: "Nhập địa chỉ" }]}>
            <Input />
          </Form.Item>

          <Form.Item name="email" label="Email" rules={[{ required: true, message: "Nhập email" }, { type: 'email', message: 'Email không hợp lệ' }]}>
            <Input />
          </Form.Item>

          <Form.Item name="phone" label="Số điện thoại">
            <Input />
          </Form.Item>

          <Form.Item name="mapEmbedUrl" label="Link nhúng Google Maps (Iframe src)">
            <Input />
          </Form.Item>

          <Form.Item name="description" label="Mô tả thêm (HTML cho phép)">
            <Input.TextArea rows={4} />
          </Form.Item>

          <Form.Item>
            <Button type="primary" htmlType="submit" icon={<SaveOutlined />} loading={loading}>
              Lưu thay đổi
            </Button>
          </Form.Item>
        </Form>
      </Card>
    </main>
  );
}

export default ContactUsPage;