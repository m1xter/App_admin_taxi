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
  status: string;
  ownerName: string;
};

type VehicleResponse = {
  id: string;
  plate: string;
  brand: string;
  model: string;
  operationalStatus: string;
  ownerName: string;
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
  const response = await fetch(`${API_URL}/api/vehicles`, {
    cache: "no-store",
  });

  if (!response.ok) {
    throw new Error(`Failed to fetch vehicles: ${response.status}`);
  }

  const vehicles: VehicleResponse[] = await response.json();

  return vehicles.map((v) => ({
    id: v.id,
    plate: v.plate,
    brand: v.brand,
    model: v.model,
    status: v.operationalStatus,
    ownerName: v.ownerName,
  }));
}
