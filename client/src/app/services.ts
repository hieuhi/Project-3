import { apiRequest } from "./api";

export type ClientFormKind = 'contact' | 'event-interest' | 'invitation' | 'registration';
export type ClientFormPayload = Record<string, any>;
export type ClientFormResult = { ok: true; reference: string; };

export async function submitClientPrototype(kind: ClientFormKind, payload: ClientFormPayload): Promise<ClientFormResult> {
    try {
        let endpoint = '';
        if (kind === 'contact') endpoint = '/api/queries'; // Or create a dedicated contact API
        if (kind === 'event-interest') endpoint = '/api/programme-interests';
        if (kind === 'invitation') endpoint = '/api/email-invitations';
        
        if (endpoint) {
            await apiRequest(endpoint, { method: 'POST', body: JSON.stringify(payload) });
        }
        
        return { ok: true, reference: `${kind}-${Date.now()}` };
    } catch (err: any) {
        throw new Error(err.message || 'Submission failed');
    }
}