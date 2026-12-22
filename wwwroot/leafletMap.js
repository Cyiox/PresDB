// wwwroot/js/leafletMap.js
export function initPropertyMap(elementId, pins) {
    const container = document.getElementById(elementId);
    if (!container || !pins || pins.length === 0) return;

    if (container._leafletMap) {
        container._leafletMap.remove();
    }

    const map = L.map(elementId);
    container._leafletMap = map;

    const osm = L.tileLayer(
        'https://tile.openstreetmap.org/{z}/{x}/{y}.png',
        {
            maxZoom: 19,
            attribution: '© <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
        }
    );

    const esriStreet = L.tileLayer(
        'https://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/{z}/{y}/{x}',
        {
            maxZoom: 19,
            attribution: 'Tiles © Esri'
        }
    );

    const esriSatellite = L.tileLayer(
        'https://server.arcgisonline.com/ArcGIS/rest/services/World_Imagery/MapServer/tile/{z}/{y}/{x}',
        {
            maxZoom: 19,
            maxNativeZoom: 18,
            attribution: 'Tiles © Esri'
        }
    );

    const esriLightGray = L.tileLayer(
        'https://server.arcgisonline.com/ArcGIS/rest/services/Canvas/World_Light_Gray_Base/MapServer/tile/{z}/{y}/{x}',
        {
            maxZoom: 19,
            maxNativeZoom: 16,
            attribution: 'Tiles © Esri'
        }
    );

    const streetLabels = L.tileLayer(
        'https://server.arcgisonline.com/arcgis/rest/services/Reference/World_Boundaries_and_Places/MapServer/tile/{z}/{y}/{x}',
        {
            maxZoom: 19,
            attribution: 'Labels © Esri'
        }
    );

    osm.addTo(map);

    const baseMaps = {
        "OpenStreetMap": osm,
        "Esri Street": esriStreet,
        "Satellite (Aerial)": esriSatellite,
        "Light Gray": esriLightGray
    };

    const layerControl = L.control.layers(baseMaps, null, { collapsed: false }).addTo(map);

    // Show "Place & Street Labels" overlay and checkbox only when Satellite is active
    map.on('baselayerchange', function (e) {
        if (e.name === "Satellite (Aerial)") {
            streetLabels.addTo(map);
            layerControl.addOverlay(streetLabels, "Place & Street Labels");
        } else {
            map.removeLayer(streetLabels);
            layerControl.removeLayer(streetLabels);
        }
    });

    const bounds = [];

    pins.forEach(pin => {
        const marker = L.marker([pin.latitude, pin.longitude]).addTo(map);
        const tag = pin.isPrimary ? 'Primary' : 'Alternate';
        marker.bindPopup(`<strong>${pin.label}</strong> (${tag})<br/>${pin.fullAddress}`);
        bounds.push([pin.latitude, pin.longitude]);
    });

    if (bounds.length === 1) {
        map.setView(bounds[0], 16);
    } else {
        map.fitBounds(bounds, { padding: [40, 40] });
    }
}

export function disposeMap(elementId) {
    const container = document.getElementById(elementId);
    if (container && container._leafletMap) {
        container._leafletMap.remove();
        delete container._leafletMap;
    }
}


// v1 without options// wwwroot/js/leafletMap.js
// export function initPropertyMap(elementId, pins) {
//     const container = document.getElementById(elementId);
//     if (!container || !pins || pins.length === 0) return;

//     if (container._leafletMap) {
//         container._leafletMap.remove();
//     }

//     const map = L.map(elementId);
//     container._leafletMap = map;

//     const osm = L.tileLayer(
//         'https://tile.openstreetmap.org/{z}/{x}/{y}.png',
//         {
//             maxZoom: 19,
//             attribution: '© <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
//         }
//     );

//     const esriStreet = L.tileLayer(
//         'https://server.arcgisonline.com/ArcGIS/rest/services/World_Street_Map/MapServer/tile/{z}/{y}/{x}',
//         {
//             maxZoom: 19,
//             attribution: 'Tiles © Esri'
//         }
//     );

//     osm.addTo(map);
//     L.control.layers({ "OpenStreetMap": osm, "Esri Street Map": esriStreet }).addTo(map);

//     const bounds = [];

//     pins.forEach(pin => {
//         const marker = L.marker([pin.latitude, pin.longitude]).addTo(map);
//         const tag = pin.isPrimary ? 'Primary' : 'Alternate';
//         marker.bindPopup(`<strong>${pin.label}</strong> (${tag})<br/>${pin.fullAddress}`);
//         bounds.push([pin.latitude, pin.longitude]);
//     });

//     if (bounds.length === 1) {
//         map.setView(bounds[0], 16);
//     } else {
//         map.fitBounds(bounds, { padding: [40, 40] });
//     }
// }

// export function disposeMap(elementId) {
//     const container = document.getElementById(elementId);
//     if (container && container._leafletMap) {
//         container._leafletMap.remove();
//         delete container._leafletMap;
//     }
// }