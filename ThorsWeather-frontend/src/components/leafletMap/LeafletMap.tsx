import { MapContainer, TileLayer, Marker } from "react-leaflet";
import L from "leaflet";
import markerIcon2x from "leaflet/dist/images/marker-icon-2x.png";
import markerIcon from "leaflet/dist/images/marker-icon.png";
import markerShadow from "leaflet/dist/images/marker-shadow.png";
import { LeafletMapController } from "./LeafletMapController.tsx";
import type { EntryAddress } from "../../services/DAWAAutocomplete/entryAddressParser.ts";

type LeafletMapProps = {
  selectedAddress: EntryAddress | null;
};

const defaultIcon = L.icon({
  iconUrl: markerIcon,
  iconRetinaUrl: markerIcon2x,
  shadowUrl: markerShadow,
  iconSize: [25, 41],
  iconAnchor: [12, 41],
  popupAnchor: [1, -34],
  shadowSize: [41, 41],
});

export const LeafletMap = ({ selectedAddress }: LeafletMapProps) => {
  return (
    <MapContainer
      center={[56.26158454, 10.08341841]}
      zoom={7}
      style={{ height: "600px", width: "50%" }}
    >
      <TileLayer
        attribution="&copy; OpenStreetMap contributors"
        url="https://tile.openstreetmap.org/{z}/{x}/{y}.png"
      />

      {selectedAddress && (
        <LeafletMapController
          center={[selectedAddress.yCoords ?? 0, selectedAddress.xCoords ?? 0]}
          zoom={15}
        />
      )}

      {selectedAddress && (
        <Marker
          position={[
            selectedAddress.yCoords ?? 0,
            selectedAddress.xCoords ?? 0,
          ]}
          icon={defaultIcon}
        >
          {/*<Popup>My first popup</Popup>*/}
        </Marker>
      )}
    </MapContainer>
  );
};
