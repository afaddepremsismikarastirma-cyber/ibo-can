using Microsoft.Extensions.Logging;
using System;
using System.Runtime.InteropServices.JavaScript;
using System.Threading;
using static System.Runtime.InteropServices.JavaScript.JSType;

mport React, { useState, useEffect } from "react";
import { StyleSheet, Text, View, FlatList, Button, Alert, Image } from "react-native";
import MapView, { Marker } from "react-native-maps";
import * as Location from "expo-location";
import { GiftedChat } from "react-native-gifted-chat";

// --- Deprem tavsiye (AI basit kurallı) ---
function generateAdvice(event, distanceKm) {
  if (!event) return "";
  const mag = event.properties.mag || 0;
  if (mag >= 7)
    return `Çok şiddetli deprem (M${mag}). Açık alana çıkın! Yaklaşık ${Math.round(
      distanceKm
    )} km uzaklıkta.`;
  if (mag >= 5)
    return `Şiddetli deprem (M${mag}). Güvenli yerde korun, sonra binayı terk et. ${Math.round(
      distanceKm
    )} km uzaklıkta.`;
  if (mag >= 4)
    return `Orta şiddette deprem (M${mag}). Eşyaları sabitle, acil çantanı hazırla. ${Math.round(
      distanceKm
    )} km uzaklıkta.`;
  return `Hafif deprem (M${mag}). Hasar beklenmiyor. ${Math.round(
    distanceKm
  )} km uzaklıkta.`;
}

// --- Mesafe hesabı (Haversine) ---
function distanceKm(lat1, lon1, lat2, lon2) {
  if ([lat1, lon1, lat2, lon2].some((v) => v == null)) return null;
  const R = 6371;
  const toRad = (x) => (x * Math.PI) / 180;
  const dLat = toRad(lat2 - lat1);
  const dLon = toRad(lon2 - lon1);
  const a =
    Math.sin(dLat / 2) * Math.sin(dLat / 2) +
    Math.cos(toRad(lat1)) *
      Math.cos(toRad(lat2)) *
      Math.sin(dLon / 2) *
      Math.sin(dLon / 2);
  const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
  return R * c;
}

export default function App() {
  const [events, setEvents] = useState([]);
  const [location, setLocation] = useState(null);
  const [messages, setMessages] = useState([]);

// USGS veri çekcd deprem-app

async function fetchUSGS() {
    try {
      const url =
        "https://earthquake.usgs.gov/fdsnws/event/1/query?format=geojson&orderby=time&limit=20&starttime=" +
        new Date(Date.now() - 24 * 60 * 60 * 1000).toISOString();
      const res = await fetch(url);
      const data = await res.json();
      setEvents(data.features || []); initialRegion ={
            {
            latitude: location?.latitude || 39.0,
  longitude: location?.longitude || 35.0,
  latitudeDelta: 5,
  longitudeDelta: 5,
}
     < MapView...
  showsUserLocation ={ true}
/>
   }

    }
    catch (e) {
      console.warn("USGS fetch failed", e);
    }
  }

  // Konum al
  async function askLocation() {
    let { status } = await Location.requestForegroundPermissionsAsync();
    if (status !== "granted") {
      Alert.alert("Konum izni verilmedi!");
      return;
    }
    let loc = await Location.getCurrentPositionAsync({});
    setLocation(loc.coords);
  }

  useEffect(() => {
    fetchUSGS();
    askLocation();
    setMessages([
      {
        _id: 1,
        text: "Merhaba! Deprem sohbetine hoş geldiniz 👋",
        createdAt: new Date(),
        user: { _id: 2, name: "Sistem" },
      },
    ]);
  }, []);

  return (
    <View style={styles.container}>
      <Text style={styles.header}>🌍 İBOCAN DSA Deprem Uygulaması</Text>

      {/* Harita */}
      <MapView
        style={styles.map}
        initialRegion={{
          latitude: 39.0,
          longitude: 35.0,
          latitudeDelta: 10,
          longitudeDelta: 10,
        }}
      >
        {events.map((ev, i) => {
          const coords = ev.geometry?.coordinates || [];
          if (coords.length < 2) return null;
          return (
            <Marker
              key={i}
              coordinate={{ latitude: coords[1], longitude: coords[0] }}
              title={M${ev.properties.mag}}
              description={ev.properties.place}
            />
          );
        })}
      </MapView>

      {/* Deprem listesi */}
      <FlatList
        style={styles.list}
        data={events}
        keyExtractor={(item, index) => index.toString()}
        renderItem={({ item }) => {
          const coords = item.geometry?.coordinates || [];
          const dist =
            location && coords.length >= 2
              ? distanceKm(location.latitude, location.longitude, coords[1], coords[0])
              : null;
          return (
            <View style={styles.item}>
              <Text style={styles.title}>
                M{item.properties.mag} - {item.properties.place}
              </Text>
              <Text style={styles.time}>
                {new Date(item.properties.time).toLocaleString()}
              </Text>
              {dist && <Text style={styles.advice}>{generateAdvice(item, dist)}</Text>}
            </View>
          );
        }}
      />

      {/* Sohbet */}
      <GiftedChat
        messages={messages}
        onSend={(newMsg) => setMessages((prev) => GiftedChat.append(prev, newMsg))}
        user={{ _id: 1, name: "Kullanıcı" }}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: "#fff" },
  header: {
    fontSize: 18,
    fontWeight: "bold",
    textAlign: "center",
    marginTop: 30,
  },
  map: { flex: 0.4 },
  list: { flex: 0.3 },
  item: { padding: 5, borderBottomWidth: 1, borderColor: "#ddd" },
  title: { fontWeight: "bold" },
  time: { fontSize: 12, color: "gray" },
  advice: { fontSize: 12, color: "darkred" },
});mport React, { useState, useEffect } from "react";
import { StyleSheet, Text, View, FlatList, Button, Alert, Image } from "react-native";
import MapView, { Marker } from "react-native-maps";
import * as Location from "expo-location";
import { GiftedChat } from "react-native-gifted-chat";

// --- Deprem tavsiye (AI basit kurallı) ---
function generateAdvice(event, distanceKm) {
  if (!event) return "";
  const mag = event.properties.mag || 0;
  if (mag >= 7)
    return `Çok şiddetli deprem (M${mag}). Açık alana çıkın! Yaklaşık ${Math.round(
      distanceKm
    )} km uzaklıkta.`;
  if (mag >= 5)
    return `Şiddetli deprem (M${mag}). Güvenli yerde korun, sonra binayı terk et. ${Math.round(
      distanceKm
    )} km uzaklıkta.`;
  if (mag >= 4)
    return `Orta şiddette deprem (M${mag}). Eşyaları sabitle, acil çantanı hazırla. ${Math.round(
      distanceKm
    )} km uzaklıkta.`;
  return `Hafif deprem (M${mag}). Hasar beklenmiyor. ${Math.round(
    distanceKm
  )} km uzaklıkta.`;
}

// --- Mesafe hesabı (Haversine) ---
function distanceKm(lat1, lon1, lat2, lon2) {
  if ([lat1, lon1, lat2, lon2].some((v) => v == null)) return null;
  const R = 6371;
  const toRad = (x) => (x * Math.PI) / 180;
  const dLat = toRad(lat2 - lat1);
  const dLon = toRad(lon2 - lon1);
  const a =
    Math.sin(dLat / 2) * Math.sin(dLat / 2) +
    Math.cos(toRad(lat1)) *
      Math.cos(toRad(lat2)) *
      Math.sin(dLon / 2) *
      Math.sin(dLon / 2);
  const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
  return R * c;
}

export default function App() {
  const [events, setEvents] = useState([]);
  const [location, setLocation] = useState(null);
  const [messages, setMessages] = useState([]);

  // USGS veri çek
  async function fetchUSGS() {
    try {
      const url =
        "https://earthquake.usgs.gov/fdsnws/event/1/query?format=geojson&orderby=time&limit=20&starttime=" +
        new Date(Date.now() - 24 * 60 * 60 * 1000).toISOString();
      const res = await fetch(url);
      const data = await res.json();
      setEvents(data.features || []);
    } catch (e) {
      console.warn("USGS fetch failed", e);
    }
  }

  // Konum al
  async function askLocation() {
    let { status } = await Location.requestForegroundPermissionsAsync();
    if (status !== "granted") {
      Alert.alert("Konum izni verilmedi!");
      return;
    }
    let loc = await Location.getCurrentPositionAsync({});
    setLocation(loc.coords);
  }

  useEffect(() => {
    fetchUSGS();
    askLocation();
    setMessages([
      {
        _id: 1,
        text: "Merhaba! Deprem sohbetine hoş geldiniz 👋",
        createdAt: new Date(),
        user: { _id: 2, name: "Sistem" },
      },
    ]);
  }, []);

  return (
    <View style={styles.container}>
      <Text style={styles.header}>🌍 İBOCAN DSA Deprem Uygulaması</Text>

      {/* Harita */}
      <MapView
        style={styles.map}
        initialRegion={{
          latitude: 39.0,
          longitude: 35.0,
          latitudeDelta: 10,
          longitudeDelta: 10,
        }}
      >
        {events.map((ev, i) => {
          const coords = ev.geometry?.coordinates || [];
          if (coords.length < 2) return null;
          return (
            <Marker
              key={i}
              coordinate={{ latitude: coords[1], longitude: coords[0] }}
              title={M${ev.properties.mag}}
              description={ev.properties.place}
            />
          );
        })}
      </MapView>

      {/* Deprem listesi */}
      <FlatList
        style={styles.list}
        data={events}
        keyExtractor={(item, index) => index.toString()}
        renderItem={({ item }) => {
          const coords = item.geometry?.coordinates || [];
          const dist =
            location && coords.length >= 2
              ? distanceKm(location.latitude, location.longitude, coords[1], coords[0])
              : null;
          return (
            <View style={styles.item}>
              <Text style={styles.title}>
                M{item.properties.mag} - {item.properties.place}
              </Text>
              <Text style={styles.time}>
                {new Date(item.properties.time).toLocaleString()}
              </Text>
              {dist && <Text style={styles.advice}>{generateAdvice(item, dist)}</Text>}
            </View>
          );
        }}
      />

      {/* Sohbet */}
      <GiftedChat
        messages={messages}
        onSend={(newMsg) => setMessages((prev) => GiftedChat.append(prev, newMsg))}
        user={{ _id: 1, name: "Kullanıcı" }}
      />
    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, backgroundColor: "#fff" },
  header: {
    fontSize: 18,
    fontWeight: "bold",
    textAlign: "center",
    marginTop: 30,
  },
  map: { flex: 0.4 },
  list: { flex: 0.3 },
  item: { padding: 5, borderBottomWidth: 1, borderColor: "#ddd" },
  title: { fontWeight: "bold" },
  time: { fontSize: 12, color: "gray" },
  advice: { fontSize: 12, color: "darkred" },
});// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
import React, { useState, useEffect } from "react";
import { StyleSheet, Text, View, FlatList, Alert } from "react-native";
import MapView, { Marker } from "react-native-maps";
import * as Location from "expo-location";
import { GiftedChat } from "react-native-gifted-chat";

function generateAdvice(event, distanceKm)
{
    if (!event) return "";
    const mag = event.properties.mag || 0;
    if (mag >= 7)
        return `Çok şiddetli deprem(M${ mag}). Açık alana çıkın! Yaklaşık ${ Math.round(distanceKm)}
    km uzaklıkta.`;
    if (mag >= 5)
        return `Şiddetli deprem(M${ mag}). Güvenli yerde korun. ${ Math.round(distanceKm)}
    km uzaklıkta.`;
    if (mag >= 4)
        return `Orta şiddette deprem(M${ mag}). Dikkatli ol. ${ Math.round(distanceKm)}
    km uzaklıkta.`;
    return `Hafif deprem(M${ mag}). Endişe etmeyin. ${ Math.round(distanceKm)}
    km uzaklıkta.`;
}

function distanceKm(lat1, lon1, lat2, lon2)
{
    if ([lat1, lon1, lat2, lon2].some((v) => v == null)) return null;
    const R = 6371;
    const toRad = (x) => (x * Math.PI) / 180;
    const dLat = toRad(lat2 - lat1);
    const dLon = toRad(lon2 - lon1);
    const a =
      Math.sin(dLat / 2) * *2 +
      Math.cos(toRad(lat1)) * Math.cos(toRad(lat2)) * Ma
      const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));
    return R * c;
    import React, { useState, useEffect }
    from "react";
    import { StyleSheet, Text, View, Alert, ActivityIndicator }
    from "react-native";
    import MapView, { Marker }
    from "react-native-maps";
    import * as Location from "expo-location";

    const USGS_URL = "https://earthquake._
        title ={`M${ ev.properties.mag}`}
    < View style ={ { flex: 1 } }>
  {/* Harita */}
  < View style ={ { flex: 0.4 } }>
    < MapView... />
  </ View >

  {/* Deprem listesi */}
  < View style ={ { flex: 0.3 } }>
    < FlatList... />
  </ View >

  {/* Sohbet */}
  < View style ={ { flex: 0.3 } }>
    < GiftedChat... />
  </ View >
</ View >
{ !location && < Text style ={ { textAlign: 'center' } }> Konum alınıyor...</ Text >}
    { events.length === 0 && < Text style ={ { textAlign: 'center' } }> Deprem verileri yükleniyor...</ Text >}
