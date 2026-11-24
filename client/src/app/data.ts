export type HeritageSite = {
  slug: string;
  name: string;
  category: string;
  region: string;
  city: string;
  era: string;
  sortYear: number;
  image: string;
  description: string;
  history: string;
  architecture: string;
  significance: string;
};

export type Programme = {
  slug: string;
  title: string;
  type: string;
  day: string;
  month: string;
  fullDate: string;
  place: string;
  image: string;
  summary: string;
  schedule: string[];
  date: string;
};

const photos = {
  amber:
      'https://images.unsplash.com/photo-1599661046289-e31897846e41?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHw0fHxJbmRpYW4lMjBoZXJpdGFnZSUyMGFyY2hpdGVjdHVyZSUyMGZvcnRzJTIwcGFsYWNlcyUyMG1vbnVtZW50c3xlbnwxfHx8fDE3OTM0MzUwMDN8MA&ixlib=rb-4.1.0&q=80&w=1400',
  doorway:
      'https://images.unsplash.com/photo-1524228529766-4d7fe5dc55ca?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwyfHxJbmRpYW4lMjBoZXJpdGFnZSUyMGFyY2hpdGVjdHVyZSUyMGZvcnRzJTIwcGFsYWNlcyUyMG1vbnVtZW50c3xlbnwxfHx8fDE3OTM0MzUwMDN8MA&ixlib=rb-4.1.0&q=80&w=1400',
  fort:
      'https://images.unsplash.com/photo-1591018653367-9c01498b3320?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwzfHxJbmRpYW4lMjBoZXJpdGFnZSUyMGFyY2hpdGVjdHVyZSUyMGZvcnRzJTIwcGFsYWNlcyUyMG1vbnVtZW50c3xlbnwxfHx8fDE3OTM0MzUwMDN8MA&ixlib=rb-4.1.0&q=80&w=1800',
  palace:
      'https://images.unsplash.com/photo-1643269877099-ea5393b80320?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHw1fHxJbmRpYW4lMjBoZXJpdGFnZSUyMGFyY2hpdGVjdHVyZSUyMGZvcnRzJTIwcGFsYWNlcyUyMG1vbnVtZW50c3xlbnwxfHx8fDE3OTM0MzUwMDN8MA&ixlib=rb-4.1.0&q=80&w=1400',
  redFort:
      'https://images.unsplash.com/photo-1519955266818-0231b63402bc?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHw2fHxJbmRpYW4lMjBoZXJpdGFnZSUyMGFyY2hpdGVjdHVyZSUyMGZvcnRzJTIwcGFsYWNlcyUyMG1vbnVtZW50c3xlbnwxfHx8fDE3OTM0MzUwMDN8MA&ixlib=rb-4.1.0&q=80&w=1400',
  hawa:
      'https://images.unsplash.com/photo-1524229648276-e66561fe45a9?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHw4fHxJbmRpYW4lMjBoZXJpdGFnZSUyMGFyY2hpdGVjdHVyZSUyMHBhbGFjZXMlMjBtb251bWVudHN8ZW58MXx8fHwxNzkzNDM1MDAzfDA&ixlib=rb-4.1.0&q=80&w=1400',
  arch:
      'https://images.unsplash.com/photo-1711980057309-d777c92a5804?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHw5fHxJbmRpYW4lMjBoZXJpdGFnZSUyMGFyY2hpdGVjdHVyZSUyMGZvcnRzJTIwcGFsYWNlcyUyMG1vbnVtZW50c3xlbnwxfHx8fDE3OTM0MzUwMDN8MA&ixlib=rb-4.1.0&q=80&w=1400',
  tomb:
      'https://images.unsplash.com/photo-1651739312933-9026620a78a5?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxMHx8SW5kaWFuJTIwaGVyaXRhZ2UlMjBhcmNoaXRlY3R1cmUlMjBmb3J0cyUyMHBhbGFjZXMlMjBtb251bWVudHN8ZW58MXx8fHwxNzkzNDM1MDAzfDA&ixlib=rb-4.1.0&q=80&w=1400',
  hawaTall:
      'https://images.unsplash.com/photo-1524230507669-5ff97982bb5e?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxMXx8SW5kaWFuJTIwaGVyaXRhZ2UlMjBhcmNoaXRlY3R1cmUlMjBmb3J0cyUyMHBhbGFjZXMlMjBtb251bWVudHN8ZW58MXx8fHwxNzkzNDM1MDAzfDA&ixlib=rb-4.1.0&q=80&w=1400',
  stone:
      'https://images.unsplash.com/photo-1629735919597-fed920b5bd84?crop=entropy&cs=tinysrgb&fit=max&fm=jpg&ixid=M3w3Nzg4Nzd8MHwxfHNlYXJjaHwxMnx8SW5kaWFuJTIwaGVyaXRhZ2UlMjBhcmNoaXRlY3R1cmUlMjBmb3J0cyUyMHBhbGFjZXMlMjBtb251bWVudHN8ZW58MXx8fHwxNzkzNDM1MDAzfDA&ixlib=rb-4.1.0&q=80&w=1400',
};

export const sites: HeritageSite[] = [
  {
    slug: 'amber-fort',
    name: 'Amber Fort',
    category: 'Forts',
    region: 'Rajasthan',
    city: 'Jaipur',
    era: '16th century',
    sortYear: 1592,
    image: photos.amber,
    description:
        'A hilltop citadel of courtyards, mirror-work halls and sweeping views, shaped by Rajput and Mughal traditions.',
    history:
        'Amber was the former capital of the Kachwaha rulers before Jaipur was founded. Raja Man Singh began the present fort complex in 1592, and successive rulers expanded it over nearly two centuries.',
    architecture:
        'The complex rises in four principal levels, each arranged around a courtyard. Red sandstone ramparts meet marble pavilions, delicate jali screens, painted gateways and the celebrated mirrored surfaces of the Sheesh Mahal.',
    significance:
        'Amber reflects a long exchange between Rajput court culture and Mughal artistic ideas. Its water systems, defensive landscape and living craft traditions make it a vital record of regional knowledge.',
  },
  {
    slug: 'hawa-mahal',
    name: 'Hawa Mahal',
    category: 'Palaces',
    region: 'Rajasthan',
    city: 'Jaipur',
    era: '18th century',
    sortYear: 1799,
    image: photos.hawa,
    description:
        'Jaipur’s famed Palace of Winds, with a rhythmic pink sandstone façade and 953 intricately screened windows.',
    history:
        'Maharaja Sawai Pratap Singh commissioned Hawa Mahal in 1799 as an extension of the City Palace. Its screened elevation allowed royal women to observe processions while remaining unseen.',
    architecture:
        'The five-storey façade resembles a crown and is composed of hundreds of projecting windows. Air moving through these small openings naturally cools the narrow interior chambers.',
    significance:
        'The building has become an emblem of Jaipur’s identity and an accessible lesson in climate-responsive design, courtly customs and the city’s distinctive rose-coloured streetscape.',
  },
  {
    slug: 'red-fort',
    name: 'Red Fort',
    category: 'Forts',
    region: 'Delhi',
    city: 'Old Delhi',
    era: '17th century',
    sortYear: 1638,
    image: photos.redFort,
    description:
        'The ceremonial heart of Mughal Delhi, enclosed by monumental red sandstone walls and elegant pavilions.',
    history:
        'Emperor Shah Jahan began the fort in 1638 when the Mughal capital moved to Shahjahanabad. For almost two centuries it served as the residence and ceremonial centre of the imperial court.',
    architecture:
        'Massive red sandstone walls protect a sequence of gardens, audience halls and marble apartments. A water channel called the Nahr-i-Bihisht once linked the principal palaces.',
    significance:
        'The fort connects imperial history with modern civic memory. India’s national flag is raised here each Independence Day, giving the site a continuing role in public life.',
  },
  {
    slug: 'safdarjungs-tomb',
    name: 'Safdarjung’s Tomb',
    category: 'Monuments',
    region: 'Delhi',
    city: 'New Delhi',
    era: '18th century',
    sortYear: 1754,
    image: photos.tomb,
    description:
        'A late Mughal garden tomb framed by charbagh pathways, arched gateways and a grand marble dome.',
    history:
        'Built in 1754 for the statesman Safdarjung, the tomb belongs to the final phase of monumental Mughal garden architecture in Delhi.',
    architecture:
        'The mausoleum stands at the centre of a four-part garden. Its tall central chamber, corner towers, recessed arches and contrasting sandstone and marble create a theatrical silhouette.',
    significance:
        'The tomb documents changing resources and aesthetics in the late Mughal period while preserving the spatial logic of the earlier imperial garden-tomb tradition.',
  },
  {
    slug: 'nahargarh-fort',
    name: 'Nahargarh Fort',
    category: 'Forts',
    region: 'Rajasthan',
    city: 'Jaipur',
    era: '18th century',
    sortYear: 1734,
    image: photos.fort,
    description:
        'A rugged Aravalli fort overlooking Jaipur, known for defensive walls and interconnected royal suites.',
    history:
        'Sawai Jai Singh II founded Nahargarh in 1734 as part of Jaipur’s defensive ring. It was later expanded as a royal retreat above the city.',
    architecture:
        'The fort follows the ridge line of the Aravallis. Madhavendra Bhawan contains suites arranged around courts, linked by corridors decorated with frescoes and ornamental details.',
    significance:
        'Nahargarh offers a rare reading of Jaipur as a planned historic city and links military architecture with leisure, landscape and popular memory.',
  },
  {
    slug: 'patrika-gate',
    name: 'Patrika Gate',
    category: 'Monuments',
    region: 'Rajasthan',
    city: 'Jaipur',
    era: '21st century',
    sortYear: 2020,
    image: photos.doorway,
    description:
        'A vivid contemporary gateway celebrating Rajasthan’s regional architecture, craft and painted traditions.',
    history:
        'Patrika Gate is a contemporary civic monument conceived as a visual introduction to the many regions and artistic traditions of Rajasthan.',
    architecture:
        'Repeated cusped arches, painted panels and symmetrical corridors reinterpret elements seen across Rajput palaces and havelis in a highly graphic modern composition.',
    significance:
        'Although new, the gate demonstrates how historic motifs continue to shape public identity, tourism and contemporary craft patronage.',
  },
  {
    slug: 'city-palace-museum',
    name: 'City Palace Museum',
    category: 'Museums',
    region: 'Rajasthan',
    city: 'Jaipur',
    era: '18th century',
    sortYear: 1727,
    image: photos.palace,
    description:
        'A royal complex and museum holding textiles, manuscripts, arms, paintings and ceremonial objects.',
    history:
        'The City Palace developed alongside Jaipur from the early eighteenth century and remains connected to the former royal family.',
    architecture:
        'Courtyards, gateways and audience halls combine Rajput planning with Mughal and later European influences. Museum galleries occupy several historic palace buildings.',
    significance:
        'Its collections connect architecture with the people, objects and rituals that animated court life, helping visitors understand heritage beyond monumental façades.',
  },
  {
    slug: 'govind-dev-ji-temple',
    name: 'Govind Dev Ji Temple',
    category: 'Temples',
    region: 'Rajasthan',
    city: 'Jaipur',
    era: '18th century',
    sortYear: 1730,
    image: photos.stone,
    description:
        'A living temple within Jaipur’s palace precinct, central to the city’s devotional and cultural rhythms.',
    history:
        'The image of Govind Dev Ji was brought to Jaipur from Vrindavan during the reign of Sawai Jai Singh II and installed within the royal precinct.',
    architecture:
        'A broad congregation hall and direct visual axis distinguish the temple. Its spatial openness supports large gatherings, music and daily ceremonial viewing.',
    significance:
        'The temple remains a living heritage place where worship, music, seasonal festivals and community memory continue to shape the historic city.',
  },
];

export const categories = ['All', 'Forts', 'Palaces', 'Monuments', 'Museums', 'Temples'];
export const regions = ['All', 'Việt Nam'];

export const programmes: Programme[] = [
  {
    slug: 'twilight-heritage-walk',
    title: 'Twilight Heritage Walk',
    type: 'History walk',
    day: '14',
    month: 'Sep',
    fullDate: '14 September 2026 · 4:30 PM–7:00 PM',
    place: 'Old Delhi',
    date: '2026-09-14',
    image: photos.redFort,
    summary:
        'Follow the lanes of Shahjahanabad at dusk with a historian, tracing markets, havelis, shrines and stories of everyday life.',
    schedule: ['Meet at Lal Qila Metro Gate 1', 'Guided walk through Chandni Chowk', 'Story circle and refreshments'],
  },
  {
    slug: 'conserving-painted-walls',
    title: 'Conserving Painted Walls',
    type: 'Workshop',
    day: '22',
    month: 'Sep',
    fullDate: '22 September 2026 · 10:00 AM–1:30 PM',
    place: 'Jaipur',
    date: '2026-09-22',
    image: photos.doorway,
    summary:
        'A practical introduction to documenting historic pigments, identifying damage and understanding ethical conservation.',
    schedule: ['Conservation briefing', 'Material demonstration', 'Guided documentation exercise'],
  },
  {
    slug: 'stories-from-the-stepwells',
    title: 'Stories from the Stepwells',
    type: 'Field visit',
    day: '05',
    month: 'Oct',
    fullDate: '5 October 2026 · 8:00 AM–2:00 PM',
    place: 'Abhaneri',
    date: '2026-10-05',
    image: photos.arch,
    summary:
        'Explore water architecture and oral history through an educator-led visit focused on community, climate and craft.',
    schedule: ['Coach departure from Jaipur', 'Guided site study', 'Community lunch and reflection'],
  },
];

export const galleryImages = [
  { src: photos.hawaTall, title: 'Windows of Jaipur', category: 'Architecture', location: 'Jaipur', heritageSlug: 'hawa-mahal' },
  { src: photos.redFort, title: 'Pavilions of the Red Fort', category: 'Field notes', location: 'Delhi', heritageSlug: 'red-fort' },
  { src: photos.doorway, title: 'Painted threshold', category: 'Craft', location: 'Jaipur', heritageSlug: 'patrika-gate' },
  { src: photos.amber, title: 'Paths across Amber', category: 'Landscape', location: 'Jaipur', heritageSlug: 'amber-fort' },
  { src: photos.arch, title: 'A framed view', category: 'Architecture', location: 'Jaipur', heritageSlug: 'amber-fort' },
  { src: photos.tomb, title: 'Garden and dome', category: 'Monuments', location: 'Delhi', heritageSlug: 'safdarjungs-tomb' },
  { src: photos.palace, title: 'Citadel skyline', category: 'Field notes', location: 'Jaipur', heritageSlug: 'city-palace-museum' },
  { src: photos.stone, title: 'Stone and shadow', category: 'Details', location: 'Jaipur', heritageSlug: 'govind-dev-ji-temple' },
];

export const heroImage = photos.fort;
