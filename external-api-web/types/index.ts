// Weather types
export interface WeatherData {
  temperature: number;
  symbol: string;
  forecast: ForecastItem[];
}

export interface ForecastItem {
  time: string;
  temperature: number;
  symbol: string;
}

// Company types
export interface Company {
  id: string;
  name: string;
  organizationNumber: string;
  address?: string;
}

export interface CompanySearchResult {
  companies: Company[];
  total: number;
  page: number;
  pageSize: number;
}

// Legal types
export interface LegalDocument {
  id: string;
  title: string;
  content: string;
  lastUpdated: string;
}

export interface LegalDocumentSummary {
  id: string;
  title: string;
  type: string;
  publishedDate: string;
  status: string;
  url: string;
}

export interface LegalSearchResult {
  documents: LegalDocumentSummary[];
  totalCount: number;
}

// Star Wars types
export interface StarWarsEntity {
  id: string;
  name?: string;
  title?: string;
  type?: string;
  details?: string;
  url?: string;
}

export interface StarWarsSearchResult {
  totalCount: number;
  entities: StarWarsEntity[];
  next?: string;
  previous?: string;
}

// Auth types
export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
}