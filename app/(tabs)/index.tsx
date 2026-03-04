import { View, Text, Pressable } from "react-native";
import { useEffect, useState } from "react";

export default function HomeScreen() {

  const [categories, setCategories] = useState([]);

  useEffect(() => {
    fetch("http://192.168.88.102:5007/api/categories")
      .then(res => res.json())
      .then(data => {
        console.log("CATEGORIES:", data);
        setCategories(data);
      })
      .catch(err => console.log(err));
  }, []);

  return (
    <View className="flex-1 bg-black px-6 justify-center">

      <View className="rounded-2xl bg-zinc-900 p-6 border border-zinc-800">

        <Text className="text-2xl text-white font-bold">
          NativeWind працює ✅
        </Text>

        <Text className="mt-2 text-zinc-300">
          React Native зробив GET запит до ASP.NET API.
        </Text>

        <Text className="text-white mt-3">
          {categories.length} categories loaded
        </Text>

        <Pressable className="mt-5 rounded-xl bg-green-500 py-3 items-center">
          <Text className="text-black font-bold text-base">
            Дивись console.log
          </Text>
        </Pressable>

      </View>

    </View>
  );
}