import { useEffect, useRef, useState, type FormEvent, type ReactNode } from 'react';
import {
  Link,
  NavLink,
  Outlet,
  ScrollRestoration,
  useLocation,
} from 'react-router';
import type { HeritageSite, Programme } from './data';
import { submitClientPrototype, type ClientFormKind } from './services';
import { useLanguage } from './LanguageContext';
import { getCurrentUser, logout } from './auth';

export type IconName =
    | 'alert'
    | 'arrow'
    | 'calendar'
    | 'check'
    | 'close'
    | 'location'
    | 'mail'
    | 'menu'
    | 'search'
    | 'user';

export function Icon({ name, className = 'h-5 w-5' }: { name: IconName; className?: string }) {
  const paths: Record<IconName, ReactNode> = {
    alert: (
        <>
          <path d="M12 8v5m0 3h.01" />
          <path d="M10.3 3.7 2.8 17a2 2 0 0 0 1.7 3h15a2 2 0 0 0 1.7-3L13.7 3.7a2 2 0 0 0-3.4 0Z" />
        </>
    ),
    arrow: <path d="M5 12h14m-5-5 5 5-5 5" />,
    calendar: (
        <>
          <path d="M7 3v3m10-3v3M4 9h16M5 5h14a1 1 0 0 1 1 1v14H4V6a1 1 0 0 1 1-1Z" />
        </>
    ),
    check: <path d="m5 12 4 4L19 6" />,
    close: <path d="m6 6 12 12M18 6 6 18" />,
    location: (
        <>
          <path d="M20 10c0 5-8 11-8 11S4 15 4 10a8 8 0 1 1 16 0Z" />
          <circle cx="12" cy="10" r="2.5" />
        </>
    ),
    mail: (
        <>
          <rect x="3" y="5" width="18" height="14" />
          <path d="m3 7 9 6 9-6" />
        </>
    ),
    menu: <path d="M4 7h16M4 12h16M4 17h16" />,
    search: (
        <>
          <circle cx="11" cy="11" r="7" />
          <path d="m16.5 16.5 4 4" />
        </>
    ),
    user: (
        <>
          <circle cx="12" cy="8" r="4" />
          <path d="M4.5 21a7.5 7.5 0 0 1 15 0" />
        </>
    ),
  };

  return (
      <svg
          aria-hidden="true"
          className={className}
          fill="none"
          viewBox="0 0 24 24"
          stroke="currentColor"
          strokeWidth="1.8"
          strokeLinecap="round"
          strokeLinejoin="round"
      >
        {paths[name]}
      </svg>
  );
}

export function Layout() {
  const [menuOpen, setMenuOpen] = useState(false);
  const { pathname } = useLocation();
  const isHome = pathname === '/';
  const { t, lang, setLang } = useLanguage();
  
  const nav = [
    [t('navSites'), '/heritage-sites'],
    [t('navExplore'), '/explore'],
    [t('navEvents'), '/events'],
    [t('navGallery'), '/gallery'],
    [t('navAbout'), '/about'],
    [t('navContact'), '/contact'],
  ];

  return (
      <div className="min-h-screen bg-[#f4efe6] text-[#29241f]">
        <header
            className={`${isHome ? 'absolute border-white/20 bg-transparent text-white' : 'relative border-white/10 bg-[#211c19] text-white'} inset-x-0 top-0 z-40 border-b`}
        >
          <div className="mx-auto flex max-w-[1440px] items-center justify-between px-5 py-5 sm:px-8 lg:px-12">
            <Link to="/" className="flex items-center gap-3" aria-label="HeritageTrail home">
            <span className="grid h-10 w-10 place-items-center border border-[#ddb878] text-lg font-semibold">
              H
            </span>
              <span>
              <span className="block font-serif text-xl leading-none tracking-wide">HeritageTrail</span>
              <span className="mt-1 block text-[9px] uppercase tracking-[0.3em] text-white/65">
                Stories carved in time
              </span>
            </span>
            </Link>

            <nav className="hidden items-center gap-6 text-[10px] font-semibold uppercase tracking-[0.15em] xl:flex">
              {nav.map(([label, to]) => (
                  <NavLink
                      key={to}
                      to={to}
                      className={({ isActive }) =>
                          `border-b py-2 transition hover:text-[#e8bd76] ${
                              isActive ? 'border-[#e8bd76] text-[#e8bd76]' : 'border-transparent'
                          }`
                      }
                  >
                    {label}
                  </NavLink>
              ))}
            </nav>

            <div className="hidden items-center gap-4 lg:flex">
              {getCurrentUser() ? (
                <>
                  <Link to="/profile" className="text-[10px] font-semibold uppercase tracking-[0.16em] transition hover:text-[#e8bd76] flex items-center gap-2">
                    <Icon name="user" className="h-4 w-4" />
                    {getCurrentUser()?.username}
                  </Link>
                  <button
                      onClick={() => { logout(); window.location.reload(); }}
                      className="border border-white px-4 py-3 text-[10px] font-semibold uppercase tracking-[0.16em] transition hover:border-[#e8bd76] hover:bg-[#e8bd76] hover:text-[#2e2119]"
                  >
                    {t('signOut')}
                  </button>
                </>
              ) : (
                <>
                  <Link
                      to="/login"
                      className="text-[10px] font-semibold uppercase tracking-[0.16em] transition hover:text-[#e8bd76]"
                  >
                    {t('signIn')}
                  </Link>
                  <Link
                      to="/register"
                      className="border border-white px-4 py-3 text-[10px] font-semibold uppercase tracking-[0.16em] transition hover:border-[#e8bd76] hover:bg-[#e8bd76] hover:text-[#2e2119]"
                  >
                    {t('joinTrail')}
                  </Link>
                </>
              )}
              <button
                  onClick={() => setLang(lang === 'en' ? 'vi' : 'en')}
                  className="border border-white/40 px-3 py-2 text-[10px] font-semibold uppercase tracking-[0.16em] transition hover:border-[#e8bd76] hover:text-[#e8bd76]"
              >
                {lang === 'en' ? 'VI' : 'EN'}
              </button>
            </div>

            <button
                className="grid h-10 w-10 place-items-center border border-white/40 xl:hidden"
                onClick={() => setMenuOpen(!menuOpen)}
                aria-label="Toggle navigation"
                aria-expanded={menuOpen}
            >
              <Icon name={menuOpen ? 'close' : 'menu'} />
            </button>
          </div>

          {menuOpen && (
              <nav className="border-t border-white/20 bg-[#261d19]/98 px-5 py-5 xl:hidden">
                {nav.map(([label, to]) => (
                    <NavLink
                        key={to}
                        to={to}
                        className="block border-b border-white/10 py-3 text-xs uppercase tracking-[0.16em]"
                        onClick={() => setMenuOpen(false)}
                    >
                      {label}
                    </NavLink>
                ))}
                {getCurrentUser() ? (
                  <>
                    <NavLink to="/profile" className="block border-b border-white/10 py-3 text-xs uppercase tracking-[0.16em]" onClick={() => setMenuOpen(false)}>
                      {getCurrentUser()?.username}
                    </NavLink>
                    <button className="block border-b border-white/10 py-3 text-xs uppercase tracking-[0.16em] text-left w-full" onClick={() => { logout(); window.location.reload(); }}>
                      {t('signOut')}
                    </button>
                  </>
                ) : (
                  <>
                    <NavLink to="/login" className="block border-b border-white/10 py-3 text-xs uppercase tracking-[0.16em]" onClick={() => setMenuOpen(false)}>
                      {t('signIn')}
                    </NavLink>
                    <NavLink to="/register" className="block border-b border-white/10 py-3 text-xs uppercase tracking-[0.16em]" onClick={() => setMenuOpen(false)}>
                      {t('joinTrail')}
                    </NavLink>
                  </>
                )}
              </nav>
          )}
        </header>
        <Outlet />
        <Footer />
        <ScrollRestoration />
      </div>
  );
}

export function Footer() {
  const { t } = useLanguage();
  return (
      <footer className="bg-[#211c19] px-5 py-14 text-white/60 sm:px-8 lg:px-12">
        <div className="mx-auto grid max-w-[1440px] gap-10 border-b border-white/10 pb-12 md:grid-cols-[1.5fr_1fr_1fr]">
          <div>
            <p className="font-serif text-2xl text-white">HeritageTrail</p>
            <p className="mt-4 max-w-sm text-sm leading-6">
              {t('footerDesc')}
            </p>
          </div>
          <div>
            <p className="eyebrow text-[#e8bd76]">{t('navExplore')}</p>
            <div className="mt-5 grid gap-3 text-sm">
              <Link to="/heritage-sites">{t('navSites')}</Link>
              <Link to="/events">{t('navEvents')}</Link>
              <Link to="/gallery">{t('navGallery')}</Link>
              <Link to="/about">{t('navAbout')}</Link>
            </div>
          </div>
          <div>
            <p className="eyebrow text-[#e8bd76]">{t('footerVisit')}</p>
            <p className="mt-5 text-sm leading-6">
              HeritageTrail Foundation
              <br />
              {t('footerAddress')}
              <br />
              hello@heritagetrail.org
            </p>
          </div>
        </div>
        <div className="mx-auto flex max-w-[1440px] flex-col gap-3 pt-7 text-[10px] uppercase tracking-[0.16em] sm:flex-row sm:justify-between">
          <p>© 2026 HeritageTrail Foundation</p>
        </div>
      </footer>
  );
}

export function PageHero({
                           eyebrow,
                           title,
                           intro,
                           image,
                         }: {
  eyebrow: string;
  title: string;
  intro: string;
  image?: string;
}) {
  return (
      <section className="relative overflow-hidden bg-[#2a211d] text-white">
        {image && (
            <>
              <img src={image} alt="" className="absolute inset-0 h-full w-full object-cover opacity-40" />
              <div className="absolute inset-0 bg-[linear-gradient(90deg,rgba(30,22,18,.96),rgba(30,22,18,.6),rgba(30,22,18,.3))]" />
            </>
        )}
        <div className="relative mx-auto max-w-[1440px] px-5 py-20 sm:px-8 lg:px-12 lg:py-28">
          <p className="eyebrow text-[#e8bd76]">{eyebrow}</p>
          <h1 className="mt-5 max-w-4xl font-serif text-5xl leading-[1.02] sm:text-6xl">{title}</h1>
          <p className="mt-6 max-w-2xl text-base leading-7 text-white/70">{intro}</p>
        </div>
      </section>
  );
}

export function SectionTitle({
                               eyebrow,
                               title,
                               intro,
                               inverted = false,
                             }: {
  eyebrow: string;
  title: string;
  intro?: string;
  inverted?: boolean;
}) {
  return (
      <div className={`flex flex-col justify-between gap-7 border-b pb-9 lg:flex-row lg:items-end ${inverted ? 'border-white/20' : 'border-[#cfc2ae]'}`}>
        <div>
          <p className={`eyebrow ${inverted ? 'text-[#e8bd76]' : 'text-[#a3412f]'}`}>{eyebrow}</p>
          <h2 className="mt-4 max-w-3xl font-serif text-4xl leading-tight sm:text-5xl">{title}</h2>
        </div>
        {intro && <p className={`max-w-md text-sm leading-6 ${inverted ? 'text-white/65' : 'text-[#6f655b]'}`}>{intro}</p>}
      </div>
  );
}

export function SiteCard({ site, featured = false }: { site: HeritageSite; featured?: boolean }) {
  const catMap: Record<string, string> = {
    'Forts': 'Pháo đài', 'Palaces': 'Cung điện', 'Museums': 'Bảo tàng', 'Temples': 'Đền/Chùa', 'Monuments': 'Di tích'
  };
  const displayCategory = catMap[site.category] || site.category;

  return (
      <article className={featured ? 'lg:col-span-2' : ''}>
        <Link to={`/heritage-sites/${site.slug}`} className="group block">
          <div
              className={`overflow-hidden bg-[#d8cbb9] ${featured ? 'h-[430px]' : 'h-[330px]'}`}
          >
            <img
                src={site.image}
                alt={site.name}
                className="h-full w-full object-cover transition duration-700 group-hover:scale-105"
            />
          </div>
          <div className="flex items-start justify-between gap-5 border-b border-[#cfc2ae] py-5">
            <div>
              <p className="eyebrow text-[#a3412f]">
                {displayCategory} · {site.era}
              </p>
              <h3 className="mt-2 font-serif text-2xl sm:text-3xl">{site.name}</h3>
              <p className="mt-2 flex items-center gap-1.5 text-xs text-[#74695e]">
                <Icon name="location" className="h-4 w-4" /> {site.city}
              </p>
              <p className="mt-3 max-w-xl text-sm leading-6 text-[#6f655b]">{site.description}</p>
            </div>
            <span className="mt-2 grid h-10 w-10 shrink-0 place-items-center border border-[#b8a793] transition group-hover:bg-[#9b3c2d] group-hover:text-white">
            <Icon name="arrow" />
          </span>
          </div>
        </Link>
      </article>
  );
}

export function ProgrammeRow({ programme }: { programme: Programme }) {
  return (
      <article className="group grid gap-4 border-b border-[#bcae9a] py-7 sm:grid-cols-[80px_1fr_auto] sm:items-center">
        <div>
          <span className="font-serif text-4xl">{programme.day}</span>
          <span className="ml-2 text-[10px] font-bold uppercase tracking-[0.2em] text-[#a3412f] sm:ml-1 sm:block">
          {programme.month}
        </span>
        </div>
        <div>
          <span className="eyebrow text-[#8b7f72]">{programme.type}</span>
          <h3 className="mt-1 font-serif text-2xl">{programme.title}</h3>
          <p className="mt-1 flex items-center gap-1 text-xs text-[#74695e]">
            <Icon name="location" className="h-4 w-4" /> {programme.place}
          </p>
          <p className="mt-3 max-w-2xl text-sm leading-6 text-[#6f655b]">{programme.summary}</p>
        </div>
        <Link
            to={`/events/${programme.slug}`}
            className="grid h-11 w-11 place-items-center border border-[#b8a793] transition group-hover:bg-[#9b3c2d] group-hover:text-white"
            aria-label={`View ${programme.title}`}
        >
          <Icon name="arrow" />
        </Link>
      </article>
  );
}

export function FormNotice({
                             state,
                             success,
                           }: {
  state: 'idle' | 'submitting' | 'success' | 'error';
  success: string;
}) {
  if (state === 'idle') return null;
  if (state === 'submitting') {
    return (
        <div className="flex items-center gap-3 border border-[#b9aa97] bg-[#f1eadf] p-4 text-sm text-[#5f554c]" role="status">
          <span className="h-4 w-4 animate-spin rounded-full border-2 border-[#9b3c2d] border-r-transparent" />
          Validating your details…
        </div>
    );
  }
  const isSuccess = state === 'success';
  return (
      <div
          className={`flex gap-3 border p-4 text-sm ${
              isSuccess
                  ? 'border-[#527057] bg-[#e6eee5] text-[#29452d]'
                  : 'border-[#a3412f] bg-[#f5e4df] text-[#7d3024]'
          }`}
          role="status"
      >
        <Icon name={isSuccess ? 'check' : 'alert'} className="h-5 w-5 shrink-0" />
        <div>
          <strong className="block">{isSuccess ? 'Thank you.' : 'We could not submit this form.'}</strong>
          <span>{isSuccess ? success : 'This is a frontend prototype. Please review the fields and try again.'}</span>
        </div>
      </div>
  );
}

export function PrototypeForm({
                                children,
                                success,
                                submitLabel,
                                kind = 'contact',
                                onSuccess,
                              }: {
  children: ReactNode;
  success: string;
  submitLabel: string;
  kind?: ClientFormKind;
  onSuccess?: () => void;
}) {
  const [state, setState] = useState<'idle' | 'submitting' | 'success' | 'error'>('idle');
  const [validationError, setValidationError] = useState('');
  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const data = new FormData(form);
    const password = String(data.get('password') ?? '');
    const confirmPassword = String(data.get('confirmPassword') ?? '');
      setValidationError('');

      if (kind === 'registration' && password !== confirmPassword) {
          setValidationError('Passwords do not match. Please try again.');
          setState('idle');
          return;
      }
    setState('submitting');
    try {
      await submitClientPrototype(kind, Object.fromEntries(data.entries()));
      setState('success');
      onSuccess?.();
      form.reset();
    } catch {
      setState('error');
    }
  }

  return (
      <form onSubmit={submit} className="space-y-5">
          <FormNotice state={state} success={success} />
          {validationError && (
              <div role="alert" className="border border-[#a3412f] bg-[#f5e4df] p-4 text-sm text-[#7d3024]">
                  {validationError}
              </div>
          )}
          {children}
        <button className="primary-button disabled:cursor-wait disabled:opacity-60" type="submit" disabled={state === 'submitting'}>
          {state === 'submitting' ? 'Submitting…' : submitLabel} <Icon name="arrow" />
        </button>
      </form>
  );
}

export function Field({
                        label, name, type = 'text', required = true, placeholder, minLength, maxLength, pattern, autoComplete, hint,
                      }: {
  label: string; name: string; type?: string; required?: boolean; placeholder?: string; minLength?: number; maxLength?: number; pattern?: string; autoComplete?: string; hint?: string;
}) {
  const hintId = hint ? `${name}-hint` : undefined;
  return (
      <label className="block">
        <span className="field-label">{label}</span>
        <input className="field-control" name={name} type={type} required={required} placeholder={placeholder} minLength={minLength} maxLength={maxLength} pattern={pattern} autoComplete={autoComplete} aria-describedby={hintId} />
        {hint && <span id={hintId} className="mt-2 block text-xs leading-5 text-[#7b7066]">{hint}</span>}
      </label>
  );
}

export function SelectField({ label, name, options }: { label: string; name: string; options: string[]; }) {
  return (
      <label className="block">
        <span className="field-label">{label}</span>
        <select className="field-control" name={name}>
          {options.map((option) => (
              <option key={option}>{option}</option>
          ))}
        </select>
      </label>
  );
}

export function Modal({ open, title, onClose, children, className = 'max-w-3xl', }: { open: boolean; title: string; onClose: () => void; children: ReactNode; className?: string; }) {
  const closeRef = useRef<HTMLButtonElement>(null);
  const previousFocusRef = useRef<HTMLElement | null>(null);

    const onCloseRef = useRef(onClose);
  
  useEffect(() => {
    onCloseRef.current = onClose;
  }, [onClose]);

  useEffect(() => {
    if (!open) return;
    const previousOverflow = document.body.style.overflow;
    previousFocusRef.current = document.activeElement as HTMLElement | null;
    document.body.style.overflow = 'hidden';
    closeRef.current?.focus();
    
    function handleKey(event: KeyboardEvent) {
      if (event.key === 'Escape') onCloseRef.current();
    }
    window.addEventListener('keydown', handleKey);
    
    return () => {
      document.body.style.overflow = previousOverflow;
      window.removeEventListener('keydown', handleKey);
      previousFocusRef.current?.focus();
    };
  }, [open]); // Chỉ phụ thuộc vào open, không phụ thuộc onClose

  if (!open) return null;
  return (
      <div className="fixed inset-0 z-50 grid place-items-center bg-[#17110e]/85 p-4 backdrop-blur-sm" role="dialog" aria-modal="true" aria-label={title} onMouseDown={onClose}>
        <div className={`relative max-h-[92vh] w-full overflow-y-auto bg-[#f4efe6] shadow-2xl ${className}`} onMouseDown={(event) => event.stopPropagation()}>
          <button ref={closeRef} onClick={onClose} className="absolute right-4 top-4 z-10 grid h-11 w-11 place-items-center bg-[#f4efe6] text-[#29241f] shadow-lg focus:outline-2 focus:outline-offset-2 focus:outline-[#e8bd76]" aria-label={`Close ${title}`}>
            <Icon name="close" />
          </button>
          {children}
        </div>
      </div>
  );
}