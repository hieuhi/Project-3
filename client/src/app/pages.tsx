import { useEffect, useMemo, useState, type FormEvent } from 'react';
import { Link, useNavigate, useParams, useSearchParams } from 'react-router';
import {
  Field,
  Icon,
  Modal,
  PageHero,
  ProgrammeRow,
  PrototypeForm,
  SectionTitle,
  SelectField,
  SiteCard,
} from './components';
import {
  categories,
  galleryImages,
  heroImage,
  programmes,
  regions,
  sites,
} from './data';
import { apiRequest, resolveImageUrl } from './api';
import { useLanguage } from './LanguageContext';
import { login, register, getCurrentUser, logout, isAuthenticated, getMyProfile, updateMyProfile } from './auth';

export function Home() {
  const navigate = useNavigate();
  const [category, setCategory] = useState('All');
  const [region, setRegion] = useState('All');
  const [joined, setJoined] = useState(false);
  const [apiSites, setApiSites] = useState<any[]>([]);
  const [apiProgrammes, setApiProgrammes] = useState<any[]>([]);
  const { t } = useLanguage();

  useEffect(() => {
    apiRequest('/api/heritage-sites/featured?count=4')
      .then((res: any) => {
        setApiSites(res.map((s: any) => ({
          slug: s.slug, name: s.name, category: s.categoryName, region: 'Việt Nam', city: s.location, era: 'Di sản', sortYear: 2024,
          image: s.primaryImageUrl ? resolveImageUrl(s.primaryImageUrl) : 'https://placehold.co/600x400?text=No+Image',
          description: s.shortDescription || '', history: '', architecture: '', significance: ''
        })));
      }).catch(console.error);

    apiRequest('/api/programmes')
      .then((res: any) => {
        setApiProgrammes(res.filter((p: any) => p.isActive).slice(0, 3).map((p: any) => {
          const d = new Date(p.startDate);
          return {
            slug: p.slug, title: p.title, type: 'Sự kiện', day: d.getDate().toString().padStart(2, '0'), month: 'Th' + (d.getMonth() + 1),
            fullDate: d.toLocaleDateString('vi-VN'), place: p.location || 'Việt Nam',
            image: p.coverImageUrl ? resolveImageUrl(p.coverImageUrl) : 'https://placehold.co/600x400?text=Event',
            summary: p.shortDescription || '', schedule: [], date: p.startDate
          };
        }));
      }).catch(console.error);
  }, []);

  function search(event: FormEvent) {
    event.preventDefault();
    navigate(`/explore?category=${encodeURIComponent(category)}&region=${encodeURIComponent(region)}`);
  }

  const displaySites = apiSites.length > 0 ? apiSites : sites;
  const displayProgrammes = apiProgrammes.length > 0 ? apiProgrammes : programmes;

  return (
      <main>
        <section className="relative min-h-[760px] overflow-hidden bg-[#2b201a] text-white">
          <img src={heroImage} onError={(e:any) => { e.target.onerror = null; e.target.src = "https://placehold.co/600x400?text=No+Image"; }} alt="Hero" className="absolute inset-0 h-full w-full object-cover" />
          <div className="absolute inset-0 bg-[linear-gradient(90deg,rgba(26,18,14,.9)_0%,rgba(26,18,14,.58)_43%,rgba(26,18,14,.16)_75%),linear-gradient(0deg,rgba(26,18,14,.5),transparent_50%)]" />
          <div className="relative mx-auto flex min-h-[760px] max-w-[1440px] items-center px-5 pb-32 pt-36 sm:px-8 lg:px-12">
            <div className="max-w-3xl">
              <div className="mb-7 flex items-center gap-4 text-[10px] font-semibold uppercase tracking-[0.32em] text-[#e5bd79]">
                <span className="h-px w-10 bg-[#e5bd79]" />
                {t('heroEyebrow')}
              </div>
              <h1 className="max-w-3xl font-serif text-5xl leading-[0.98] sm:text-6xl lg:text-[88px]">
                {t('heroTitle1')}
                <span className="block italic text-[#e8bd76]">{t('heroTitle2')}</span>
              </h1>
              <p className="mt-7 max-w-xl text-base leading-7 text-white/75 sm:text-lg">{t('heroDesc')}</p>
              <div className="mt-9 flex flex-col gap-3 sm:flex-row">
                <Link to="/explore" className="primary-button justify-center">{t('heroBtn1')} <Icon name="arrow" /></Link>
                <Link to="/events" className="inline-flex min-h-13 items-center justify-center gap-4 border border-white/60 px-6 py-3 text-xs font-bold uppercase tracking-[0.18em] text-white transition hover:border-[#e8bd76] hover:text-[#e8bd76]">{t('heroBtn2')} <Icon name="calendar" /></Link>
              </div>
            </div>
          </div>
        </section>

        <form onSubmit={search} className="relative z-10 mx-auto -mt-16 grid max-w-6xl bg-[#fffdf8] shadow-[0_25px_70px_rgba(53,40,29,.18)] md:grid-cols-[1fr_1fr_auto]">
          <label className="border-b border-[#ded4c4] px-7 py-5 md:border-b-0 md:border-r">
            <span className="field-label text-[#9b3c2d]">{t('searchLabel')}</span>
            <select value={category} onChange={(e) => setCategory(e.target.value)} className="w-full bg-transparent py-1 font-serif text-xl outline-none">
              {categories.map((item) => <option key={item}>{item}</option>)}
            </select>
          </label>
          <label className="border-b border-[#ded4c4] px-7 py-5 md:border-b-0">
            <span className="field-label text-[#9b3c2d]">{t('regionLabel')}</span>
            <select value={region} onChange={(e) => setRegion(e.target.value)} className="w-full bg-transparent py-1 font-serif text-xl outline-none">
              {regions.map((item) => <option key={item} value={item}>{item === 'All' ? 'Tất cả' : 'Việt Nam'}</option>)}
            </select>
          </label>
          <button className="flex min-h-20 items-center justify-center gap-3 bg-[#9b3c2d] px-10 text-xs font-bold uppercase tracking-[0.2em] text-white transition hover:bg-[#7d3024]"><Icon name="search" /> {t('searchBtn')}</button>
        </form>

        <section className="page-section">
          <SectionTitle eyebrow={t('collectionEyebrow')} title={t('collectionTitle')} intro={t('collectionDesc')} />
          <div className="mt-10 grid gap-x-7 gap-y-12 sm:grid-cols-2 lg:grid-cols-3">
            {displaySites.slice(0, 4).map((site, index) => <SiteCard key={site.slug} site={site} featured={index === 0} />)}
          </div>
          <div className="mt-12 text-center"><Link to="/heritage-sites" className="secondary-button">{t('navSites')} <Icon name="arrow" /></Link></div>
        </section>

        <section className="grid bg-[#25201d] text-white lg:grid-cols-2">
          <div className="relative min-h-[560px]"><img src={galleryImages[4].src} onError={(e:any) => { e.target.onerror = null; e.target.src = "https://placehold.co/600x400?text=No+Image"; }} alt="" className="absolute inset-0 h-full w-full object-cover" /></div>
          <div className="flex items-center px-6 py-20 sm:px-12 lg:px-20">
            <div className="max-w-xl">
              <p className="eyebrow text-[#e8bd76]">{t('moreThanMonuments')}</p>
              <h2 className="mt-5 font-serif text-4xl leading-tight sm:text-5xl">{t('heritageLives')}</h2>
              <p className="mt-7 text-base leading-7 text-white/65">{t('heritagePlatformDesc')}</p>
              <div className="mt-10 grid grid-cols-3 border-y border-white/15 py-7">
                {[['120+', t('sitesStat')], ['18', t('regionsStat')], ['36', t('programmesStat')]].map(([value, label]) => (
                    <div key={label}><strong className="block font-serif text-3xl text-[#e8bd76]">{value}</strong><span className="eyebrow mt-1 block text-white/50">{label}</span></div>
                ))}
              </div>
              <Link to="/about" className="mt-9 inline-flex items-center gap-4 text-xs font-bold uppercase tracking-[0.18em] text-[#e8bd76]">{t('preservationMission')} <Icon name="arrow" /></Link>
            </div>
          </div>
        </section>

        <section className="page-section">
          <div className="grid gap-12 lg:grid-cols-[0.75fr_1.25fr]">
            <div>
              <p className="eyebrow text-[#a3412f]">{t('joinUsField')}</p>
              <h2 className="mt-4 font-serif text-4xl leading-tight sm:text-5xl">{t('upcomingProgrammes')}</h2>
              <p className="mt-6 max-w-sm text-sm leading-6 text-[#6f655b]">{t('walkListen')}</p>
              <Link to="/events" className="secondary-button mt-8">{t('viewAllProgrammes')} <Icon name="arrow" /></Link>
            </div>
            <div className="border-t border-[#bcae9a]">{displayProgrammes.map((p) => <ProgrammeRow key={p.slug} programme={p} />)}</div>
          </div>
        </section>

        <section className="bg-[#ded3c3] px-5 py-24 sm:px-8 lg:px-12">
          <div className="mx-auto max-w-[1440px]">
            <SectionTitle eyebrow={t('fieldNotes')} title={t('fromArchive')} />
            <div className="mt-10 grid auto-rows-[220px] gap-3 sm:grid-cols-2 lg:grid-cols-4">
              {galleryImages.slice(0, 4).map((img, i) => (
                  <Link to="/gallery" key={img.src} className={`overflow-hidden ${i === 0 ? 'sm:row-span-2' : ''} ${i === 2 ? 'lg:col-span-2' : ''}`}>
                    <img src={img.src} onError={(e:any) => { e.target.onerror = null; e.target.src = "https://placehold.co/600x400?text=No+Image"; }} alt={img.title} className="h-full w-full object-cover transition duration-700 hover:scale-105" />
                  </Link>
              ))}
            </div>
          </div>
        </section>

        <section className="bg-[#983b2d] px-5 py-20 text-white sm:px-8 lg:px-12">
          <div className="mx-auto grid max-w-6xl gap-10 lg:grid-cols-[1fr_1.2fr] lg:items-end">
            <div><p className="eyebrow text-[#efca8b]">{t('keepHeritageClose')}</p><h2 className="mt-4 font-serif text-4xl leading-tight sm:text-5xl">{t('walkWithUs')}<br />{t('keepStoriesAlive')}</h2></div>
            <form onSubmit={(e) => { e.preventDefault(); setJoined(true); }} className="flex flex-col gap-3 sm:flex-row">
              <label className="sr-only" htmlFor="home-email">Email</label>
              <input id="home-email" required type="email" placeholder={t('yourEmail')} className="min-h-14 flex-1 border border-white/35 bg-transparent px-5 text-sm placeholder:text-white/55 outline-none focus:border-[#f1ce93]" />
              <button className="min-h-14 bg-[#f0cd91] px-7 text-xs font-bold uppercase tracking-[0.18em] text-[#39281e] transition hover:bg-white">{t('joinCommunity')}</button>
            </form>
          </div>
        </section>
      </main>
  );
}

function SiteFilters({ category, region, onCategory, onRegion, sort, onSort }: any) {
  const { t } = useLanguage();
  const catMap: Record<string, string> = { 'All': 'Tất cả', 'Forts': 'Pháo đài', 'Palaces': 'Cung điện', 'Museums': 'Bảo tàng', 'Temples': 'Đền/Chùa', 'Monuments': 'Di tích' };
  return (
      <div className={`grid gap-4 border-y border-[#cfc2ae] py-6 sm:grid-cols-2 ${onSort ? 'lg:grid-cols-3' : ''}`}>
        <label><span className="field-label">{t('filterCategory')}</span>
          <select className="field-control" value={category} onChange={(e) => onCategory(e.target.value)}>
            {categories.map((item) => <option key={item} value={item}>{catMap[item] || item}</option>)}
          </select>
        </label>
        <label><span className="field-label">{t('filterRegion')}</span>
          <select className="field-control" value={region} onChange={(e) => onRegion(e.target.value)}>
            {regions.map((item) => <option key={item} value={item}>{item === 'All' ? 'Tất cả' : 'Việt Nam'}</option>)}
          </select>
        </label>
        {onSort && (
            <label><span className="field-label">{t('filterSort')}</span>
              <select className="field-control" value={sort} onChange={(e) => onSort(e.target.value)}>
                <option value="featured">{t('featured')}</option>
                <option value="name">Tên A-Z</option>
                <option value="oldest">Cũ nhất</option>
                <option value="newest">Mới nhất</option>
              </select>
            </label>
        )}
      </div>
  );
}

export function HeritageSitesPage() {
  const { t } = useLanguage();
  const [category, setCategory] = useState('All');
  const [region, setRegion] = useState('All');
  const [sort, setSort] = useState('featured');
  const [apiSites, setApiSites] = useState<any[]>([]);

  useEffect(() => {
    apiRequest('/api/heritage-sites?pageSize=100').then((res: any) => {
      setApiSites(res.items.map((s: any) => ({
        slug: s.slug, name: s.name, category: s.categoryName, region: 'Việt Nam', city: s.location, era: 'Di sản', sortYear: 2024,
        image: s.primaryImageUrl ? resolveImageUrl(s.primaryImageUrl) : 'https://placehold.co/600x400?text=No+Image',
        description: s.shortDescription || '', history: '', architecture: '', significance: ''
      })));
    }).catch(console.error);
  }, []);

  const currentSites = apiSites.length > 0 ? apiSites : sites;
  const filtered = useMemo(() => {
    const matches = currentSites.filter((site) => (category === 'All' || site.category === category) && (region === 'All' || site.region === region));
    if (sort === 'name') return [...matches].sort((a, b) => a.name.localeCompare(b.name));
    if (sort === 'oldest') return [...matches].sort((a, b) => a.sortYear - b.sortYear);
    if (sort === 'newest') return [...matches].sort((a, b) => b.sortYear - a.sortYear);
    return matches;
  }, [category, region, sort, currentSites]);

  return (
      <main>
        <PageHero eyebrow={t('collectionEyebrow')} title={t('collectionTitle')} intro={t('collectionDesc')} image={sites[0].image} />
        <section className="page-section">
          <SiteFilters category={category} region={region} onCategory={setCategory} onRegion={setRegion} sort={sort} onSort={setSort} />
          <div className="my-8 flex items-center justify-between text-sm text-[#6f655b]">
            <p>{filtered.length} {t('placesFound')}</p>
            <button onClick={() => { setCategory('All'); setRegion('All'); setSort('featured'); }} className="font-semibold text-[#9b3c2d]">{t('resetFilters')}</button>
          </div>
          {filtered.length ? (
              <div className="grid gap-x-7 gap-y-12 sm:grid-cols-2 lg:grid-cols-3">
                {filtered.map((site) => <SiteCard key={site.slug} site={site} />)}
              </div>
          ) : (
              <div className="border border-[#cfc2ae] px-6 py-20 text-center" role="status">
                <p className="font-serif text-3xl">{t('noSites')}</p>
                <button className="secondary-button mt-7" onClick={() => { setCategory('All'); setRegion('All'); setSort('featured'); }}>{t('resetFilters')}</button>
              </div>
          )}
        </section>
      </main>
  );
}

export function HeritageDetailPage() {
  const { t } = useLanguage();
  const { slug } = useParams();
  const [activeImage, setActiveImage] = useState(0);
  const [site, setSite] = useState<any>(null);
  const [loading, setLoading] = useState(true);
  
  // Invite State
  const [inviteOpen, setInviteOpen] = useState(false);
  const [inviteEmail, setInviteEmail] = useState('');
  const [inviteName, setInviteName] = useState('');
  const [inviteMessage, setInviteMessage] = useState('');
  const [inviteStatus, setInviteStatus] = useState<'idle' | 'submitting' | 'success' | 'error'>('idle');
  const [inviteError, setInviteError] = useState('');

  useEffect(() => {
    setLoading(true);
    apiRequest(`/api/heritage-sites/${slug}`).then((res: any) => {
      const primary = res.images?.find((i:any) => i.isPrimary)?.imageUrl || res.images?.[0]?.imageUrl;
      setSite({
        id: res.id, slug: res.slug, name: res.name, category: res.categoryName, region: 'Việt Nam', city: res.location, era: 'Di sản',
        image: primary ? resolveImageUrl(primary) : 'https://placehold.co/600x400?text=No+Image',
        description: res.shortDescription || '', history: res.historicalBackground || '', architecture: res.architectureAndSignificance || '', significance: '',
        images: res.images || []
      });
    }).catch(() => setSite(null)).finally(() => setLoading(false));
  }, [slug]);

  const handleInviteSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!isAuthenticated()) {
      setInviteError('Vui lòng đăng nhập để gửi lời mời.');
      setInviteStatus('error');
      return;
    }
    setInviteStatus('submitting');
    setInviteError('');

    try {
      await apiRequest('/api/email-invitations', {
        method: 'POST',
        body: JSON.stringify({
          heritageSiteId: site.id,
          recipientEmail: inviteEmail,
          recipientName: inviteName,
          personalMessage: inviteMessage
        })
      });
      setInviteStatus('success');
      setInviteEmail('');
      setInviteName('');
      setInviteMessage('');
    } catch (err: any) {
      setInviteError(err.message || 'Gửi email thất bại.');
      setInviteStatus('error');
    }
  };

  if (loading) return <div className="p-20 text-center">Đang tải...</div>;
  if (!site) return <NotFoundPage />;

  const siteGallery = site.images && site.images.length > 0 ? site.images.map((img:any) => ({ src: resolveImageUrl(img.imageUrl), alt: site.name })) : [{ src: site.image, alt: site.name }];

  return (
      <main>
        <PageHero eyebrow={`${site.category} · ${site.era}`} title={site.name} intro={site.description} image={site.image} />
        <section className="page-section">
          <div className="grid gap-12 lg:grid-cols-[1fr_320px]">
            <div className="space-y-12">
              {[[t('detailHistory'), site.history], [t('detailArchitecture'), site.architecture], [t('detailSignificance'), site.significance]].map(([title, copy]) => (
                  <article key={title} className="border-b border-[#cfc2ae] pb-10">
                    <p className="eyebrow text-[#a3412f]">{t('detailDiscover')}</p>
                    <h2 className="mt-3 font-serif text-3xl">{title}</h2>
                    <div className="mt-5 max-w-3xl text-base leading-8 text-[#5f554c]" dangerouslySetInnerHTML={{ __html: copy || '' }} />
                  </article>
              ))}
            </div>
            <aside className="h-fit border border-[#c8baaa] bg-[#fffdf8] p-7">
              <p className="eyebrow text-[#a3412f]">{t('detailNotes')}</p>
              <dl className="mt-5 space-y-5 text-sm">
                <div><dt className="font-semibold">{t('detailLocation')}</dt><dd className="mt-1 text-[#6f655b]">{site.city}</dd></div>
                <div><dt className="font-semibold">{t('detailBestTime')}</dt><dd className="mt-1 text-[#6f655b]">Tháng 10 - 3 · Buổi sáng</dd></div>
                <div><dt className="font-semibold">{t('detailAccessibility')}</dt><dd className="mt-1 text-[#6f655b]">{t('detailAccessibilityDesc')}</dd></div>
              </dl>
              <Link to="/contact" className="primary-button mt-7 w-full justify-center">{t('detailAsk')} <Icon name="arrow" /></Link>
              <button onClick={() => setInviteOpen(true)} className="secondary-button mt-3 w-full justify-center">{t('detailInvite')} <Icon name="mail" /></button>
            </aside>
          </div>
        </section>
        <section className="bg-[#25201d] px-5 py-20 text-white sm:px-8 lg:px-12">
          <div className="mx-auto max-w-[1440px]">
            <SectionTitle eyebrow={t('detailLookCloser')} title={`${site.name} in detail`} intro={t('detailSelectImg')} inverted />
            <div className="mt-10 grid gap-3 lg:grid-cols-[1.6fr_.8fr]">
              <div className="h-[480px] overflow-hidden bg-black/20"><img src={siteGallery[activeImage]?.src} onError={(e:any) => { e.target.onerror = null; e.target.src = "https://placehold.co/600x400?text=No+Image"; }} alt={siteGallery[activeImage]?.alt} className="h-full w-full object-cover" /></div>
              <div className="grid grid-cols-3 gap-3 lg:grid-cols-1">
                {siteGallery.map((image: any, index: number) => (
                    <button key={`${image.src}-${index}`} onClick={() => setActiveImage(index)} className={`h-32 overflow-hidden border-2 lg:h-[112px] ${activeImage === index ? 'border-[#e8bd76]' : 'border-transparent'}`}>
                      <img src={image.src} onError={(e:any) => { e.target.onerror = null; e.target.src = "https://placehold.co/600x400?text=No+Image"; }} alt="" className="h-full w-full object-cover" />
                    </button>
                ))}
              </div>
            </div>
          </div>
        </section>
        <section className="bg-[#ded3c3] px-5 py-20 sm:px-8 lg:px-12">
          <div className="mx-auto max-w-[1440px]">
            <SectionTitle eyebrow={t('detailFindWay')} title={t('detailLocation')} intro={t('detailMapDesc')} />
            <div className="map-pattern relative mt-10 h-[420px] overflow-hidden border border-[#b9aa97] bg-[#d6c8b5]">
              <div className="absolute left-[52%] top-[46%] grid h-14 w-14 -translate-x-1/2 -translate-y-1/2 place-items-center rounded-full bg-[#9b3c2d] text-white shadow-xl"><Icon name="location" /></div>
              <div className="absolute bottom-5 left-5 bg-[#fffdf8] p-5 shadow-lg"><strong className="font-serif text-xl">{site.name}</strong><p className="mt-1 text-sm text-[#6f655b]">{site.city}</p></div>
            </div>
          </div>
        </section>
        
        {/* Modal Mời bạn bè */}
        <Modal open={inviteOpen} title="Mời bạn bè" onClose={() => setInviteOpen(false)}>
          <div className="p-8">
            <h2 className="font-serif text-2xl mb-4">Gửi lời mời khám phá</h2>
            
            {inviteStatus === 'success' ? (
              <div className="border border-[#527057] bg-[#e6eee5] p-6 text-center text-[#29452d]">
                <strong className="block text-lg mb-2">Gửi thành công!</strong>
                <span>Lời mời đã được gửi đến email của bạn bè.</span>
                <button className="primary-button mt-6 w-full justify-center" onClick={() => setInviteOpen(false)}>Đóng</button>
              </div>
            ) : (
              <form onSubmit={handleInviteSubmit} className="space-y-4">
                {inviteStatus === 'error' && (
                  <div className="border border-[#a3412f] bg-[#f5e4df] p-3 text-sm text-[#7d3024]">{inviteError}</div>
                )}
                <label className="block">
                  <span className="field-label">Email người nhận</span>
                  <input className="field-control" type="email" required value={inviteEmail} onChange={(e) => setInviteEmail(e.target.value)} placeholder="VD: banthan@example.com" />
                </label>
                <label className="block">
                  <span className="field-label">Tên người nhận (Tùy chọn)</span>
                  <input className="field-control" type="text" value={inviteName} onChange={(e) => setInviteName(e.target.value)} placeholder="VD: Nguyễn Văn A" />
                </label>
                <label className="block">
                  <span className="field-label">Lời nhắn (Tùy chọn)</span>
                  <textarea className="field-control" rows={3} value={inviteMessage} onChange={(e) => setInviteMessage(e.target.value)} placeholder="Hãy cùng tôi khám phá địa điểm tuyệt vời này nhé!" />
                </label>
                <button type="submit" className="primary-button w-full justify-center" disabled={inviteStatus === 'submitting'}>
                  {inviteStatus === 'submitting' ? 'Đang gửi...' : 'Gửi lời mời'} <Icon name="mail" />
                </button>
              </form>
            )}
          </div>
        </Modal>
      </main>
  );
}
export function ExplorePage() {
  const [params, setParams] = useSearchParams();
  const { t } = useLanguage();

  const searched = params.get('q') ?? '';
  const category = params.get('category') ?? 'All';
  const region = params.get('region') ?? 'All';

  const [query, setQuery] = useState(searched);
  const [apiSites, setApiSites] = useState<any[]>([]);

  useEffect(() => {
    apiRequest('/api/heritage-sites?pageSize=100').then((res: any) => {
      setApiSites(res.items.map((s: any) => ({
        slug: s.slug, name: s.name, category: s.categoryName, region: 'Việt Nam', city: s.location, era: 'Di sản', sortYear: 2024,
        image: s.primaryImageUrl ? resolveImageUrl(s.primaryImageUrl) : 'https://placehold.co/600x400?text=No+Image',
        description: s.shortDescription || '', history: '', architecture: '', significance: ''
      })));
    }).catch(console.error);
  }, []);

  useEffect(() => {
    setQuery(searched);
  }, [searched]);

  const currentSites = apiSites.length > 0 ? apiSites : sites;

  const results = useMemo(() => {
    return currentSites.filter((site) => {
      const text = `${site.name} ${site.city} ${site.region} ${site.category} ${site.era} ${site.description}`.toLowerCase();
      const matchSearch = !searched || text.includes(searched.toLowerCase());
      const matchCat = category === 'All' || site.category === category;
      const matchReg = region === 'All' || site.region === region;
      return matchSearch && matchCat && matchReg;
    });
  }, [searched, category, region, currentSites]);

  function update(key: string, value: string) {
    const next = new URLSearchParams(params);
    next.set(key, value);
    setParams(next);
  }

  return (
      <main>
        <PageHero eyebrow="Khám phá" title="Tìm kiếm Di sản" intro="Tìm kiếm địa điểm, thành phố hoặc câu chuyện, sau đó tinh chỉnh bộ sưu tập theo loại hình và khu vực." />
        <section className="page-section">
          <form onSubmit={(e) => { e.preventDefault(); update('q', query.trim()); }} className="grid bg-[#fffdf8] shadow-[0_18px_55px_rgba(53,40,29,.12)] md:grid-cols-[1fr_auto]">
            <label className="flex min-h-20 items-center gap-4 px-6">
              <Icon name="search" className="h-6 w-6 text-[#9b3c2d]" />
              <span className="sr-only">Tìm kiếm</span>
              <input value={query} onChange={(e) => setQuery(e.target.value)} placeholder="Tìm kiếm Chùa Một Cột, Hà Nội..." className="w-full bg-transparent text-base outline-none placeholder:text-[#9b9187]" />
            </label>
            <button className="bg-[#9b3c2d] px-9 py-5 text-xs font-bold uppercase tracking-[0.18em] text-white">Tìm kiếm</button>
          </form>
          <div className="mt-8"><SiteFilters category={category} region={region} onCategory={(v) => update('category', v)} onRegion={(v) => update('region', v)} /></div>
          <p className="my-8 text-sm text-[#6f655b]">Hiển thị {results.length} kết quả{searched ? ` cho "${searched}"` : ''}</p>
          {(searched || category !== 'All' || region !== 'All') && (
              <div className="-mt-4 mb-8 flex flex-wrap gap-2">
                {searched && <span className="border border-[#c8baaa] px-3 py-1.5 text-xs">Từ khóa: {searched}</span>}
                {category !== 'All' && <span className="border border-[#c8baaa] px-3 py-1.5 text-xs">{category}</span>}
                {region !== 'All' && <span className="border border-[#c8baaa] px-3 py-1.5 text-xs">{region}</span>}
                <button onClick={() => { setQuery(''); setParams({}); }} className="px-3 py-1.5 text-xs font-semibold text-[#9b3c2d] underline underline-offset-4">Xóa tất cả</button>
              </div>
          )}
          {results.length ? (
              <div className="grid gap-x-7 gap-y-12 sm:grid-cols-2 lg:grid-cols-3">{results.map((site) => <SiteCard key={site.slug} site={site} />)}</div>
          ) : (
              <div className="border border-[#cfc2ae] px-6 py-20 text-center">
                <p className="font-serif text-3xl">Không tìm thấy kết quả phù hợp.</p>
                <button className="secondary-button mt-7" onClick={() => { setQuery(''); setParams({}); }}>Xóa tìm kiếm</button>
              </div>
          )}
        </section>
      </main>
  );
}

export function EventsPage() {
  const [apiProgrammes, setApiProgrammes] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const { t } = useLanguage();

  useEffect(() => {
    apiRequest('/api/programmes').then((res: any) => {
      setApiProgrammes(res.filter((p: any) => p.isActive).map((p: any) => {
        const d = new Date(p.startDate);
        return { slug: p.slug, title: p.title, type: 'Sự kiện', day: d.getDate().toString().padStart(2, '0'), month: 'Th' + (d.getMonth() + 1), fullDate: d.toLocaleDateString('vi-VN'), place: p.location || 'Việt Nam', image: p.coverImageUrl ? resolveImageUrl(p.coverImageUrl) : 'https://placehold.co/600x400?text=Event', summary: p.shortDescription || '', schedule: [], date: p.startDate };
      }));
    }).finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="p-20 text-center">Đang tải...</div>;

  const today = new Date();
  const upcoming = apiProgrammes.filter(p => new Date(p.date) >= today).sort((a,b) => new Date(a.date).getTime() - new Date(b.date).getTime());
  const past = apiProgrammes.filter(p => new Date(p.date) < today).sort((a,b) => new Date(b.date).getTime() - new Date(a.date).getTime());

  return (
      <main>
        <PageHero eyebrow="Chương trình" title="Sự kiện & Lễ hội" intro="Tham gia các hoạt động văn hóa, triển lãm và lễ hội cùng chúng tôi." image={sites[0]?.image} />
        <section className="page-section">
          <SectionTitle eyebrow="Sắp diễn ra" title="Chương trình sắp tới" intro="Các sự kiện bạn có thể đăng ký tham gia." />
          {upcoming.length > 0 ? <div className="mt-10 border-t border-[#bcae9a]">{upcoming.map(p => <ProgrammeRow key={p.slug} programme={p} />)}</div> : <p className="mt-8 text-[#6f655b]">Hiện tại chưa có chương trình nào sắp diễn ra.</p>}
        </section>
        {past.length > 0 && (
          <section className="bg-[#ded3c3] px-5 py-20 sm:px-8 lg:px-12">
            <div className="mx-auto max-w-[1440px]">
              <SectionTitle eyebrow="Đã diễn ra" title="Chương trình trong quá khứ" />
              <div className="mt-10 border-t border-[#bcae9a]">{past.map(p => <ProgrammeRow key={p.slug} programme={p} />)}</div>
            </div>
          </section>
        )}
      </main>
  );
}

export function EventDetailPage() {
  const { slug } = useParams();
  const [event, setEvent] = useState<any>(null);
  const [loading, setLoading] = useState(true);
  const [regState, setRegState] = useState<'idle' | 'submitting' | 'success' | 'error'>('idle');
  const [regMsg, setRegMsg] = useState('');
  const { t } = useLanguage();

  useEffect(() => {
    apiRequest('/api/programmes').then((res: any) => {
      const found = res.find((p: any) => p.slug === slug);
      if (found) {
        setEvent({ id: found.id, slug: found.slug, title: found.title, type: 'Sự kiện', place: found.location || 'Việt Nam', image: found.coverImageUrl ? resolveImageUrl(found.coverImageUrl) : 'https://placehold.co/600x400?text=Event', summary: found.fullDescription || '', date: new Date(found.startDate).toLocaleDateString('vi-VN') });
      }
    }).finally(() => setLoading(false));
  }, [slug]);

  async function registerInterest(e: FormEvent<HTMLFormElement>) {
    e.preventDefault();
    if (!isAuthenticated()) { setRegMsg("Vui lòng đăng nhập để đăng ký tham gia."); setRegState('error'); return; }
    setRegState('submitting'); setRegMsg('');
    const data = new FormData(e.currentTarget);
    try {
      await apiRequest('/api/programme-interests', { method: 'POST', body: JSON.stringify({ programmeId: event.id, phoneNumber: data.get('phone'), message: data.get('message') }) });
      setRegState('success');
    } catch (err: any) { setRegMsg(err.message || 'Đăng ký thất bại.'); setRegState('error'); }
  }

  if (loading) return <div className="p-20 text-center">Đang tải...</div>;
  if (!event) return <NotFoundPage />;

  return (
      <main>
        <PageHero eyebrow={`${t('navEvents')} · ${event.date}`} title={event.title} intro={event.place} image={event.image} />
        <section className="page-section">
          <div className="grid gap-12 lg:grid-cols-[1fr_350px]">
            <div className="space-y-8">
              <div>
                <p className="eyebrow text-[#a3412f]">{t('detailDiscover')}</p>
                <h2 className="mt-3 font-serif text-3xl">Chi tiết chương trình</h2>
                <div className="mt-5 text-base leading-8 text-[#5f554c]" dangerouslySetInnerHTML={{ __html: event.summary }} />
              </div>
            </div>
            <aside className="h-fit border border-[#c8baaa] bg-[#fffdf8] p-7">
              <p className="eyebrow text-[#a3412f]">{t('detailAsk')}</p>
              <h3 className="mt-2 font-serif text-2xl mb-4">Đăng ký tham gia</h3>
              {regState === 'success' ? (
                <div className="border border-[#527057] bg-[#e6eee5] p-4 text-sm text-[#29452d]">Đăng ký thành công! Ban tổ chức sẽ liên hệ với bạn sớm nhất.</div>
              ) : (
                <form onSubmit={registerInterest} className="space-y-4">
                  {regState === 'error' && <div className="text-sm text-[#a3412f] bg-[#f5e4df] p-3 border border-[#a3412f]">{regMsg}</div>}
                  <label className="block"><span className="field-label">Số điện thoại</span><input className="field-control" name="phone" required placeholder="0987654321" /></label>
                  <label className="block"><span className="field-label">Lời nhắn (Tùy chọn)</span><textarea className="field-control" name="message" rows={3} placeholder="Tôi muốn tham gia..." /></label>
                  <button className="primary-button w-full justify-center" disabled={regState === 'submitting'}>{regState === 'submitting' ? 'Đang gửi...' : 'Xác nhận đăng ký'} <Icon name="arrow" /></button>
                </form>
              )}
            </aside>
          </div>
        </section>
      </main>
  );
}

export function GalleryPage() {
  const [gallery, setGallery] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const { t } = useLanguage();

  useEffect(() => {
    apiRequest('/api/gallery').then((res: any) => {
      setGallery(res.filter((img: any) => img.isActive).map((img: any) => ({ src: resolveImageUrl(img.imageUrl), title: img.caption || 'Hình ảnh di sản' })));
    }).finally(() => setLoading(false));
  }, []);

  if (loading) return <div className="p-20 text-center">Đang tải thư viện...</div>;

  return (
      <main>
        <PageHero eyebrow="Thư viện" title="Góc nhìn Di sản" intro="Những khoảnh khắc đẹp về các di sản văn hóa và sự kiện." />
        <section className="page-section">
          {gallery.length > 0 ? (
            <div className="grid auto-rows-[250px] gap-4 sm:grid-cols-2 lg:grid-cols-4">
              {gallery.map((image, index) => (
                <div key={index} className={`group relative overflow-hidden ${index % 5 === 0 ? 'sm:row-span-2' : ''} ${index % 7 === 0 ? 'lg:col-span-2' : ''}`}>
                  <img src={image.src} onError={(e:any) => { e.target.onerror = null; e.target.src = "https://placehold.co/600x400?text=No+Image"; }} alt={image.title} className="h-full w-full object-cover transition duration-700 group-hover:scale-110" />
                  <div className="absolute inset-0 bg-gradient-to-t from-black/70 to-transparent opacity-0 transition group-hover:opacity-100 flex items-end p-5"><p className="text-white font-serif text-xl">{image.title}</p></div>
                </div>
              ))}
            </div>
          ) : <div className="text-center py-20 text-[#6f655b]">Thư viện ảnh hiện đang trống.</div>}
        </section>
      </main>
  );
}

export function AboutPage() {
  return (
      <main>
        <PageHero eyebrow="Giới thiệu" title="Về HeritageTrail" intro="Nền tảng kết nối cộng đồng với những giá trị văn hóa, lịch sử ngàn năm của dân tộc." />
        <section className="page-section">
          <div className="mx-auto max-w-3xl space-y-12">
            <div>
              <h2 className="font-serif text-3xl mb-4">Sứ mệnh của chúng tôi</h2>
              <p className="text-base leading-8 text-[#5f554c]">HeritageTrail ra đời với mong muốn bảo tồn và lan tỏa những giá trị di sản văn hóa độc đáo của Việt Nam. Chúng tôi tin rằng mỗi viên đá, mỗi mái chùa đều chứa đựng những câu chuyện lịch sử hào hùng và những bài học quý giá.</p>
            </div>
            <div>
              <h2 className="font-serif text-3xl mb-4">Tầm nhìn</h2>
              <p className="text-base leading-8 text-[#5f554c]">Trở thành nền tảng số hàng đầu về khám phá di sản tại Việt Nam, nơi cộng đồng có thể học hỏi, trải nghiệm và chung tay gìn giữ những giá trị truyền thống tốt đẹp.</p>
            </div>
          </div>
        </section>
      </main>
  );
}

export function ContactPage() {
  const [state, setState] = useState<'idle' | 'submitting' | 'success' | 'error'>('idle');
  const [errorMsg, setErrorMsg] = useState('');
  const { t } = useLanguage();

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    if (!isAuthenticated()) { setErrorMsg("Vui lòng đăng nhập để gửi câu hỏi."); setState('error'); return; }
    setState('submitting'); setErrorMsg('');
    const data = new FormData(event.currentTarget);
    try {
      await apiRequest('/api/queries', { method: 'POST', body: JSON.stringify({ subject: data.get('subject'), message: data.get('message') }) });
      setState('success'); (event.target as HTMLFormElement).reset();
    } catch (err: any) { setErrorMsg(err.message || 'Gửi thất bại.'); setState('error'); }
  }

  return (
      <main>
        <PageHero eyebrow={t('navContact')} title="Liên hệ với chúng tôi" intro="Gửi câu hỏi hoặc yêu cầu hỗ trợ, chúng tôi sẽ phản hồi sớm nhất có thể." />
        <section className="mx-auto max-w-4xl px-5 py-20 sm:px-8 lg:py-28">
          <div className="bg-[#fffdf8] p-7 shadow-[0_18px_55px_rgba(53,40,29,.1)] sm:p-10">
            {state === 'success' ? (
                <div className="border border-[#527057] bg-[#e6eee5] p-6 text-center text-[#29452d]" role="status">
                  <strong className="block text-lg mb-2">Gửi thành công!</strong>
                  <span>Cảm ơn bạn đã liên hệ. Chúng tôi sẽ sớm phản hồi.</span>
                  <button className="secondary-button mt-6" onClick={() => setState('idle')}>Gửi câu hỏi khác</button>
                </div>
            ) : (
                <form onSubmit={submit} className="space-y-5">
                  {state === 'error' && <div role="alert" className="border border-[#a3412f] bg-[#f5e4df] p-4 text-sm text-[#7d3024]">{errorMsg}</div>}
                  <label className="block"><span className="field-label">Tiêu đề câu hỏi</span><input className="field-control" name="subject" required minLength={3} placeholder="VD: Hỏi về lịch sử Chùa Một Cột" /></label>
                  <label className="block"><span className="field-label">Nội dung chi tiết</span><textarea className="field-control min-h-[150px]" name="message" required minLength={10} placeholder="Nhập câu hỏi của bạn..." /></label>
                  <button className="primary-button w-full justify-center" disabled={state === 'submitting'}>{state === 'submitting' ? 'Đang gửi...' : 'Gửi câu hỏi'} <Icon name="arrow" /></button>
                </form>
            )}
          </div>
        </section>
      </main>
  );
}

export function RegisterPage() {
  const navigate = useNavigate();
  const [state, setState] = useState<'idle' | 'submitting' | 'error'>('idle');
  const [errorMsg, setErrorMsg] = useState('');

  async function handleRegister(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setState('submitting'); setErrorMsg('');
    const data = new FormData(event.currentTarget);
    const username = String(data.get('username') || '');
    const fullName = String(data.get('fullName') || '');
    const email = String(data.get('email') || '');
    const password = String(data.get('password') || '');
    const confirmPassword = String(data.get('confirmPassword') || '');
    const dateOfBirth = String(data.get('dateOfBirth') || '');

    if (password !== confirmPassword) { setErrorMsg('Mật khẩu xác nhận không khớp.'); setState('error'); return; }
    try {
      await register(username, email, password, fullName, dateOfBirth || undefined);
      navigate('/login');
    } catch (err: any) { setErrorMsg(err.message || 'Đăng ký thất bại.'); setState('error'); }
  }

  return (
      <main>
        <PageHero eyebrow="Tạo tài khoản" title="Tham gia cộng đồng HeritageTrail" intro="Điền thông tin cá nhân để bắt đầu hành trình khám phá." />
        <section className="mx-auto max-w-4xl px-5 py-20 sm:px-8 lg:py-28">
          <form onSubmit={handleRegister} className="space-y-5 bg-[#fffdf8] p-7 shadow-[0_18px_55px_rgba(53,40,29,.1)] sm:p-10">
            {state === 'error' && <div role="status" className="border border-[#a3412f] bg-[#f5e4df] p-4 text-sm text-[#7d3024]">{errorMsg}</div>}
            <div>
              <p className="eyebrow text-[#a3412f]">Thông tin cá nhân</p>
              <div className="mt-5 grid gap-5 sm:grid-cols-2">
                <label className="block"><span className="field-label">Tên đăng nhập</span><input className="field-control" name="username" type="text" required minLength={3} /></label>
                <label className="block"><span className="field-label">Họ và tên</span><input className="field-control" name="fullName" type="text" required minLength={2} /></label>
                <label className="block"><span className="field-label">Email</span><input className="field-control" name="email" type="email" required /></label>
                <label className="block"><span className="field-label">Ngày sinh</span><input className="field-control" name="dateOfBirth" type="date" /></label>
                <label className="block"><span className="field-label">Mật khẩu</span><input className="field-control" name="password" type="password" required minLength={6} /></label>
                <label className="block"><span className="field-label">Xác nhận mật khẩu</span><input className="field-control" name="confirmPassword" type="password" required minLength={6} /></label>
              </div>
            </div>
            <button className="primary-button w-full justify-center" disabled={state === 'submitting'}>{state === 'submitting' ? 'Đang đăng ký...' : 'Đăng ký tài khoản'} <Icon name="arrow" /></button>
            <p className="mt-7 border-t border-[#cfc2ae] pt-6 text-center text-sm text-[#6f655b]">Đã có tài khoản? <Link to="/login" className="font-semibold text-[#9b3c2d]">Đăng nhập</Link></p>
          </form>
        </section>
      </main>
  );
}
export function LoginPage() {
  const navigate = useNavigate();
  const [state, setState] = useState<'idle' | 'submitting' | 'error'>('idle');
  const [errorMsg, setErrorMsg] = useState('');

  async function handleLogin(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setState('submitting'); setErrorMsg('');
    const data = new FormData(event.currentTarget);
    const username = String(data.get('username') || '');
    const password = String(data.get('password') || '');
    try {
      const res = await login(username, password);
      if (res.token) { navigate('/'); window.location.reload(); }
    } catch (err: any) { setErrorMsg(err.message || 'Đăng nhập thất bại.'); setState('error'); }
  }

  return (
      <main>
        <PageHero eyebrow="Chào mừng trở lại" title="Đăng nhập vào HeritageTrail" intro="Truy cập để lưu trữ và quản lý di sản của bạn." />
        <section className="mx-auto max-w-xl px-5 py-20 sm:px-8 lg:py-28">
          <form onSubmit={handleLogin} className="space-y-5 bg-[#fffdf8] p-7 shadow-[0_18px_55px_rgba(53,40,29,.1)] sm:p-10">
            {state === 'error' && <div role="status" className="border border-[#a3412f] bg-[#f5e4df] p-4 text-sm text-[#7d3024]">{errorMsg}</div>}
            <label className="block"><span className="field-label">Tên đăng nhập</span><input className="field-control" name="username" type="text" required autoComplete="username" /></label>
            <label className="block"><span className="field-label">Mật khẩu</span><input className="field-control" name="password" type="password" required minLength={6} autoComplete="current-password" /></label>
            <button className="primary-button w-full justify-center" disabled={state === 'submitting'}>{state === 'submitting' ? 'Đang đăng nhập...' : 'Đăng nhập'} <Icon name="arrow" /></button>
            <p className="border-t border-[#cfc2ae] pt-6 text-center text-sm">Chưa có tài khoản? <Link to="/register" className="font-semibold text-[#9b3c2d]">Đăng ký ngay</Link></p>
          </form>
        </section>
      </main>
  );
}

export function ProfilePage() {
  const navigate = useNavigate();
  const [user, setUser] = useState<any>(null);
  const [profile, setProfile] = useState<any>({});
  const [queries, setQueries] = useState<any[]>([]);
  const [interests, setInterests] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [activeTab, setActiveTab] = useState<'queries' | 'interests'>('queries');
  
  const [isEditModalOpen, setIsEditModalOpen] = useState(false);

  useEffect(() => {
    const u = getCurrentUser();
    if (!u) { navigate('/login'); return; }
    setUser(u);

    Promise.all([
      getMyProfile().catch(() => ({})),
      apiRequest('/api/queries/my').catch(() => []),
      apiRequest('/api/programme-interests/my').catch(() => [])
    ]).then(([profileData, queriesData, interestsData]) => {
      setProfile(profileData || {});
      setQueries(queriesData || []);
      setInterests(interestsData || []);
    }).finally(() => setLoading(false));
  }, [navigate]);

  async function handleUpdateProfile(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const data = new FormData(event.currentTarget);
    const fullName = String(data.get('fullName') || '');
    const dateOfBirth = String(data.get('dateOfBirth') || '');
    const phoneNumber = String(data.get('phoneNumber') || '');
    const occupation = String(data.get('occupation') || '');

    try {
      await updateMyProfile({ fullName, dateOfBirth: dateOfBirth || null, phoneNumber, occupation });
      const newProfile = await getMyProfile();
      setProfile(newProfile);
      setIsEditModalOpen(false);
    } catch (err: any) {
      alert(err.message || 'Cập nhật thất bại');
    }
  }

  if (!user) return null;

  return (
      <main>
        <PageHero eyebrow="Tài khoản của bạn" title={`Xin chào, ${profile.fullName || user.username}`} intro="Quản lý thông tin cá nhân và hoạt động của bạn." />
        <section className="page-section">
          <div className="grid gap-8 lg:grid-cols-[320px_1fr]">
            <aside className="h-fit border border-[#cfc2ae] bg-[#fffdf8] p-7">
              <div className="grid h-24 w-24 place-items-center bg-[#2a211d] font-serif text-3xl text-[#e8bd76]">{user.username?.charAt(0).toUpperCase()}</div>
              <h2 className="mt-5 font-serif text-2xl">{user.username}</h2>
              <p className="mt-1 text-sm text-[#6f655b]">{user.email}</p>
              
              <dl className="mt-7 space-y-4 border-t border-[#cfc2ae] pt-6 text-sm">
                <div><dt className="font-semibold">Họ và tên</dt><dd className="text-[#6f655b]">{profile.fullName || 'Chưa cập nhật'}</dd></div>
                <div><dt className="font-semibold">Số điện thoại</dt><dd className="text-[#6f655b]">{profile.phoneNumber || 'Chưa cập nhật'}</dd></div>
                <div><dt className="font-semibold">Nghề nghiệp</dt><dd className="text-[#6f655b]">{profile.occupation || 'Chưa cập nhật'}</dd></div>
                <div><dt className="font-semibold">Ngày sinh</dt><dd className="text-[#6f655b]">{profile.dateOfBirth ? new Date(profile.dateOfBirth).toLocaleDateString('vi-VN') : 'Chưa cập nhật'}</dd></div>
                <div><dt className="font-semibold">Vai trò</dt><dd className="text-[#6f655b]">{user.role === 'Admin' ? 'Quản trị viên' : 'Thành viên'}</dd></div>
              </dl>
              
              <button onClick={() => setIsEditModalOpen(true)} className="primary-button mt-6 w-full justify-center">Cập nhật thông tin</button>
              <button onClick={() => { logout(); navigate('/'); window.location.reload(); }} className="secondary-button mt-3 w-full justify-center">Đăng xuất</button>
            </aside>

            <div>
              <div className="flex border-b border-[#cfc2ae] mb-8">
                <button onClick={() => setActiveTab('queries')} className={`px-6 py-4 font-serif text-xl transition-colors ${activeTab === 'queries' ? 'border-b-2 border-[#9b3c2d] text-[#9b3c2d]' : 'text-[#6f655b] hover:text-[#9b3c2d]'}`}>Lịch sử câu hỏi</button>
                <button onClick={() => setActiveTab('interests')} className={`px-6 py-4 font-serif text-xl transition-colors ${activeTab === 'interests' ? 'border-b-2 border-[#9b3c2d] text-[#9b3c2d]' : 'text-[#6f655b] hover:text-[#9b3c2d]'}`}>Chương trình tham gia</button>
              </div>

              {loading ? (
                <div className="text-center py-10">Đang tải dữ liệu...</div>
              ) : (
                <div>
                  {activeTab === 'queries' && (
                    <section>
                      <SectionTitle eyebrow="Câu hỏi của bạn" title="Lịch sử gửi câu hỏi" />
                      {queries.length === 0 ? (<p className="mt-5 text-sm text-[#6f655b]">Bạn chưa gửi câu hỏi nào.</p>) : (
                        <div className="mt-5 border border-[#cfc2ae] bg-[#fffdf8] divide-y divide-[#cfc2ae]">
                          {queries.map((q: any) => (
                            <div key={q.id} className="p-5">
                              <div className="flex justify-between items-start mb-2">
                                <h4 className="font-serif text-xl">{q.subject}</h4>
                                <span className={`text-xs font-bold px-2 py-1 rounded-full ${q.status === 2 ? 'bg-green-100 text-green-700' : 'bg-orange-100 text-orange-700'}`}>{q.status === 2 ? 'Đã trả lời' : 'Chờ xử lý'}</span>
                              </div>
                              <p className="text-sm text-[#5f554c] mb-3">{q.message}</p>
                              {q.responses && q.responses.length > 0 && (
                                <div className="bg-[#f1eadf] p-3 border-l-2 border-[#9b3c2d] text-sm text-[#5f554c]">
                                  <strong className="block mb-1 text-[#9b3c2d]">Phản hồi từ Admin:</strong>
                                  {q.responses.map((r: any) => (<div key={r.id} className="mb-2 last:mb-0">{r.responseText}<span className="block text-xs text-gray-500 mt-1">{new Date(r.createdAt).toLocaleDateString('vi-VN')}</span></div>))}
                                </div>
                              )}
                            </div>
                          ))}
                        </div>
                      )}
                    </section>
                  )}
                  {activeTab === 'interests' && (
                    <section>
                      <SectionTitle eyebrow="Sự kiện đã đăng ký" title="Chương trình tham gia" />
                      {interests.length === 0 ? (<p className="mt-5 text-sm text-[#6f655b]">Bạn chưa đăng ký sự kiện nào.</p>) : (
                        <div className="mt-5 border border-[#cfc2ae] bg-[#fffdf8] divide-y divide-[#cfc2ae]">
                          {interests.map((i: any) => (
                            <div key={i.id} className="p-5 flex justify-between items-center">
                              <div><h4 className="font-serif text-xl text-[#9b3c2d]">{i.programmeTitle}</h4><p className="text-sm text-[#6f655b] mt-1">SĐT: {i.phoneNumber} | Đăng ký ngày: {new Date(i.createdAt).toLocaleDateString('vi-VN')}</p></div>
                              <span className={`text-xs font-bold px-3 py-1.5 rounded-full ${i.status === 1 ? 'bg-green-100 text-green-700' : i.status === 2 ? 'bg-red-100 text-red-700' : 'bg-orange-100 text-orange-700'}`}>{i.status === 1 ? 'Đã duyệt' : i.status === 2 ? 'Từ chối' : 'Chờ duyệt'}</span>
                            </div>
                          ))}
                        </div>
                      )}
                    </section>
                  )}
                </div>
              )}
            </div>
          </div>
        </section>

        <Modal open={isEditModalOpen} title="Cập nhật thông tin cá nhân" onClose={() => setIsEditModalOpen(false)}>
          <form onSubmit={handleUpdateProfile} className="p-8 space-y-4">
            <label className="block"><span className="field-label">Họ và tên</span><input className="field-control" name="fullName" defaultValue={profile.fullName} required /></label>
            <label className="block"><span className="field-label">Ngày sinh</span><input className="field-control" name="dateOfBirth" type="date" defaultValue={profile.dateOfBirth ? new Date(profile.dateOfBirth).toISOString().split('T')[0] : ''} /></label>
            <label className="block"><span className="field-label">Số điện thoại</span><input className="field-control" name="phoneNumber" defaultValue={profile.phoneNumber} /></label>
            <label className="block"><span className="field-label">Nghề nghiệp</span><input className="field-control" name="occupation" defaultValue={profile.occupation} /></label>
            <button type="submit" className="primary-button w-full justify-center mt-6">Lưu thay đổi</button>
          </form>
        </Modal>
      </main>
  );
}
export function NotFoundPage() {
  return (
      <main className="grid min-h-[70vh] place-items-center bg-[#2a211d] px-5 py-24 text-center text-white">
        <div>
          <p className="eyebrow text-[#e8bd76]">404</p>
          <h1 className="mt-4 font-serif text-5xl">Không tìm thấy trang</h1>
          <p className="mt-5 text-white/65">Trang bạn đang tìm kiếm không tồn tại hoặc đã bị di chuyển.</p>
          <Link to="/" className="primary-button mt-9">Về trang chủ <Icon name="arrow" /></Link>
        </div>
      </main>
  );
}
