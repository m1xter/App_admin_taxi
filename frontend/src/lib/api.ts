const API_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:8080";

export type HealthResponse = {
  status: string;
  service: string;
  framework: string;
  database: string;
  timestamp: string;
};

export type Taxi = {
  id: string;
  plate: string;
  brand: string;
  model: string;
  year: number;
  status: string;
  driverId: string | null;
  driverName: string | null;
  createdAt: string;
};

export async function fetchHealth(): Promise<HealthResponse> {
  const response = await fetch(`${API_URL}/api/health`, {
    cache: "no-store",
  });

  if (!response.ok) {
    throw new Error(`Health check failed: ${response.status}`);
  }

  return response.json();
}

export async function fetchTaxisFromApi(): Promise<Taxi[]> {
  const response = await fetch(`${API_URL}/api/taxis`, {
    cache: "no-store",
  });

  if (!response.ok) {
    throw new Error(`Failed to fetch taxis: ${response.status}`);
  }

  return response.json();
}
