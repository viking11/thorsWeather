import { useMap } from "react-leaflet";
import { useEffect } from "react";

type LeafletMapControllerProps = {
  center: [number, number];
  zoom: number;
};

// useMap must be a child of MapContainer
export const LeafletMapController = ({
  center,
  zoom,
}: LeafletMapControllerProps) => {
  const map = useMap();
  const [lat, lng] = center;

  useEffect(() => {
    map.flyTo([lat, lng], zoom, { duration: 1 });
  }, [map, lat, lng, zoom]);

  return null;
};
