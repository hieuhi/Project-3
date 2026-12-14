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
      message.error(err.message || "Failed to load data");
    }
  }

  useEffect(() => {
    load();
  }, []);

  async function onFinish(values) {
    setLoading(true);
    try {
      await updateContactUs(values);
      message.success("Contact information updated");
      load();
    } catch (err) {
      message.error(err.message || "Failed to save");
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="admin-main">
      <div className="page-heading">
        <div>
          <span className="page-kicker">CONTENT MANAGEMENT</span>
          <h1>Contact Us Page</h1>
          <p>Edit contact information displayed on the website</p>
        </div>
      </div>

      <Card style={{ maxWidth: 800 }}>
        <Form form={form} layout="vertical" onFinish={onFinish}>
          <Form.Item name="address" label="Address" rules={[{ required: true, message: "Enter address" }]}>
            <Input />
          </Form.Item>

          <Form.Item name="email" label="Email" rules={[{ required: true, message: "Enter email" }, { type: 'email', message: 'Invalid email address' }]}>
            <Input />
          </Form.Item>

          <Form.Item name="phone" label="Phone Number">
            <Input />
          </Form.Item>

          <Form.Item name="mapEmbedUrl" label="Google Maps Embed URL (Iframe src)">
            <Input />
          </Form.Item>

          <Form.Item name="description" label="Additional Description (HTML allowed)">
            <Input.TextArea rows={4} />
          </Form.Item>

          <Form.Item>
            <Button type="primary" htmlType="submit" icon={<SaveOutlined />} loading={loading}>
              Save Changes
            </Button>
          </Form.Item>
        </Form>
      </Card>
    </main>
  );
}

export default ContactUsPage;