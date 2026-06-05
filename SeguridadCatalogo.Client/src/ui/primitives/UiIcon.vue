<script setup>
import {
  AlertTriangle,
  Archive,
  ArrowLeft,
  ArrowRight,
  AtSign,
  BadgeInfo,
  BarChart3,
  Barcode,
  BatteryCharging,
  Bell,
  BriefcaseBusiness,
  Building2,
  Camera,
  CarFront,
  Check,
  ChevronDown,
  ChevronLeft,
  ChevronRight,
  CircleCheck,
  CircleDollarSign,
  CircleHelp,
  CircleX,
  ClipboardList,
  Clock3,
  DoorClosed,
  Download,
  Eye,
  EyeOff,
  Facebook,
  FileBox,
  FileText,
  Filter,
  Gauge,
  Github,
  Grid2x2,
  Headphones,
  Home,
  Image,
  Info,
  Instagram,
  LayoutDashboard,
  LayoutGrid,
  Leaf,
  Linkedin,
  List,
  LoaderCircle,
  LockKeyhole,
  LogOut,
  Mail,
  MapPinned,
  Menu,
  MessageCircle,
  MessageSquareQuote,
  MoreVertical,
  Music2,
  Network,
  Package,
  PackageCheck,
  Pencil,
  Phone,
  Pin,
  Play,
  Plus,
  RefreshCw,
  Reply,
  Rocket,
  Router,
  Search,
  Send,
  SendHorizontal,
  Settings,
  Shield,
  ShieldAlert,
  ShoppingCart,
  Siren,
  SlidersHorizontal,
  Smartphone,
  Sparkles,
  Star,
  Sun,
  Tag,
  Target,
  Trash2,
  Twitter,
  Upload,
  User,
  Users,
  Wifi,
  Wrench,
  X,
  Youtube,
  Zap
} from "lucide-vue-next"

import { computed } from "vue"

const props = defineProps({
  name: {
    type: String,
    required: true
  },
  size: {
    type: Number,
    default: 20
  },
  strokeWidth: {
    type: Number,
    default: 2
  }
})

const icons = {
  archive: Archive,
  upload: Upload,

  alert: AlertTriangle,
  alertTriangle: AlertTriangle,
  warning: AlertTriangle,

  layoutGrid: LayoutGrid,
  gridLayout: LayoutGrid,

  layoutDashboard: LayoutDashboard,
  dashboard: LayoutDashboard,
  "layout-dashboard": LayoutDashboard,

  arrowLeft: ArrowLeft,
  "arrow-left": ArrowLeft,
  back: ArrowLeft,

  arrowRight: ArrowRight,
  "arrow-right": ArrowRight,
  next: ArrowRight,

  badgeInfo: BadgeInfo,
  infoBadge: BadgeInfo,

  barChart: BarChart3,
  "bar-chart": BarChart3,
  chart: BarChart3,
  report: BarChart3,
  reports: BarChart3,

  barcode: Barcode,
  code: Barcode,
  sku: Barcode,

  battery: BatteryCharging,
  batteryCharging: BatteryCharging,
  "battery-charging": BatteryCharging,
  storage: BatteryCharging,

  bell: Bell,
  notification: Bell,
  notifications: Bell,

  briefcase: BriefcaseBusiness,
  briefcaseBusiness: BriefcaseBusiness,
  "briefcase-business": BriefcaseBusiness,
  project: BriefcaseBusiness,
  projects: BriefcaseBusiness,

  building: Building2,
  building2: Building2,

  camera: Camera,
  cctv: Camera,

  car: CarFront,
  carFront: CarFront,
  "car-front": CarFront,

  cart: ShoppingCart,
  shoppingCart: ShoppingCart,
  "shopping-cart": ShoppingCart,

  check: Check,
  success: Check,

  checkCircle: CircleCheck,
  circleCheck: CircleCheck,
  "circle-check": CircleCheck,
  approved: CircleCheck,
  published: CircleCheck,

  chevronDown: ChevronDown,
  "chevron-down": ChevronDown,

  chevronLeft: ChevronLeft,
  "chevron-left": ChevronLeft,

  chevronRight: ChevronRight,
  "chevron-right": ChevronRight,

  clipboard: ClipboardList,
  clipboardList: ClipboardList,
  "clipboard-list": ClipboardList,
  request: ClipboardList,
  requests: ClipboardList,
  petition: ClipboardList,
  petitions: ClipboardList,

  clock: Clock3,
  clock3: Clock3,
  "clock-3": Clock3,
  time: Clock3,
  pending: Clock3,

  close: X,
  x: X,

  xCircle: CircleX,
  circleX: CircleX,
  "circle-x": CircleX,
  rejected: CircleX,

  dollar: CircleDollarSign,
  money: CircleDollarSign,
  price: CircleDollarSign,
  savings: CircleDollarSign,
  ahorro: CircleDollarSign,
  circleDollarSign: CircleDollarSign,
  "circle-dollar-sign": CircleDollarSign,

  door: DoorClosed,
  doorClosed: DoorClosed,
  "door-closed": DoorClosed,

  download: Download,

  edit: Pencil,
  pencil: Pencil,

  efficiency: Gauge,
  gauge: Gauge,
  performance: Gauge,

  eye: Eye,
  view: Eye,

  eyeOff: EyeOff,
  "eye-off": EyeOff,
  hide: EyeOff,

  facebook: Facebook,
  instagram: Instagram,

  fence: ShieldAlert,
  gate: ShieldAlert,
  barrier: ShieldAlert,
  shieldAlert: ShieldAlert,
  "shield-alert": ShieldAlert,

  file: FileText,
  fileText: FileText,
  "file-text": FileText,
  document: FileText,

  fileBox: FileBox,
  "file-box": FileBox,
  filePackage: FileBox,
  resource: FileBox,

  filter: Filter,

  sliders: SlidersHorizontal,
  slidersHorizontal: SlidersHorizontal,
  "sliders-horizontal": SlidersHorizontal,
  controls: SlidersHorizontal,

  grid: Grid2x2,
  grid2x2: Grid2x2,
  "grid-2x2": Grid2x2,

  headphones: Headphones,
  support: Headphones,

  help: CircleHelp,
  helpCircle: CircleHelp,
  "help-circle": CircleHelp,
  circleHelp: CircleHelp,
  "circle-help": CircleHelp,
  question: CircleHelp,

  home: Home,

  image: Image,
  picture: Image,

  info: Info,

  leaf: Leaf,
  eco: Leaf,
  ecology: Leaf,
  sustentable: Leaf,
  sustainability: Leaf,

  list: List,

  loader: LoaderCircle,
  loading: LoaderCircle,
  spinner: LoaderCircle,
  loaderCircle: LoaderCircle,
  "loader-circle": LoaderCircle,

  lock: LockKeyhole,
  lockKeyhole: LockKeyhole,
  "lock-keyhole": LockKeyhole,
  password: LockKeyhole,

  logout: LogOut,
  logOut: LogOut,
  "log-out": LogOut,
  exit: LogOut,

  mail: Mail,
  email: Mail,

  mapPin: MapPinned,
  mapPinned: MapPinned,
  "map-pinned": MapPinned,
  location: MapPinned,

  menu: Menu,

  message: MessageCircle,
  messageCircle: MessageCircle,
  "message-circle": MessageCircle,
  comment: MessageCircle,
  comments: MessageCircle,
  chat: MessageCircle,

  messageSquareQuote: MessageSquareQuote,
  "message-square-quote": MessageSquareQuote,
  quote: MessageSquareQuote,
  testimonial: MessageSquareQuote,
  testimonials: MessageSquareQuote,

  more: MoreVertical,
  moreVertical: MoreVertical,
  "more-vertical": MoreVertical,
  dots: MoreVertical,

  network: Network,
  redes: Network,

  package: Package,
  box: Package,
  product: Package,
  products: Package,

  panel: Package,
  panels: Package,
  solarPanel: Package,
  "solar-panel": Package,

  phone: Phone,
  whatsapp: Phone,

  play: Play,
  video: Play,

  plus: Plus,
  add: Plus,

  reply: Reply,
  answer: Reply,
  respond: Reply,

  rocket: Rocket,
  launch: Rocket,
  new: Rocket,

  router: Router,

  search: Search,

  send: Send,
  submit: Send,

  settings: Settings,
  config: Settings,

  shield: Shield,
  security: Shield,
  warranty: Shield,
  garantia: Shield,

  siren: Siren,
  alarm: Siren,
  alarma: Siren,

  smartHome: Wifi,
  houseWifi: Wifi,
  "house-wifi": Wifi,

  smartphone: Smartphone,
  mobile: Smartphone,

  sparkles: Sparkles,
  magic: Sparkles,

  star: Star,
  rating: Star,

  sun: Sun,
  solar: Sun,
  sunlight: Sun,

  tag: Tag,
  brand: Tag,

  target: Target,
  goal: Target,

  trash: Trash2,
  trash2: Trash2,
  "trash-2": Trash2,
  delete: Trash2,

  user: User,
  users: Users,
  client: Users,
  clients: Users,

  wifi: Wifi,
  wireless: Wifi,

  wrench: Wrench,
  service: Wrench,
  installation: Wrench,
  instalacion: Wrench,

  zap: Zap,
  energy: Zap,
  energia: Zap,
  lightning: Zap,
  power: Zap,

  packageCheck: PackageCheck,
  "package-check": PackageCheck,

  youtube: Youtube,
  linkedin: Linkedin,

  xSocial: Twitter,
  twitter: Twitter,

  threads: AtSign,
  pinterest: Pin,
  telegram: SendHorizontal,
  sendHorizontal: SendHorizontal,
  "send-horizontal": SendHorizontal,

  github: Github,

  tiktok: Music2,
  music: Music2,
  music2: Music2,

  refresh: RefreshCw,
  refreshCw: RefreshCw,
  "refresh-cw": RefreshCw
}

const component = computed(() => icons[props.name] || Info)
</script>

<template>
  <component
    :is="component"
    :size="size"
    :stroke-width="strokeWidth"
    aria-hidden="true"
  />
</template>
