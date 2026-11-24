import { createContext, useContext, useState, type ReactNode } from 'react';
import { dictionary, type Language } from './dictionary';

type LanguageContextType = { lang: Language; setLang: (lang: Language) => void; t: (key: keyof typeof dictionary['en']) => string; };
const LanguageContext = createContext<LanguageContextType | undefined>(undefined);

export function LanguageProvider({ children }: { children: ReactNode }) {
  const [lang, setLang] = useState<Language>('vi');
  const t = (key: keyof typeof dictionary['en']) => dictionary[lang][key] || key;
  return <LanguageContext.Provider value={{ lang, setLang, t }}>{children}</LanguageContext.Provider>;
}
export function useLanguage() {
  const context = useContext(LanguageContext);
  if (!context) throw new Error('useLanguage must be used within LanguageProvider');
  return context;
}