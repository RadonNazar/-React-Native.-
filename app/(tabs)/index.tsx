import { View, Text, Pressable } from "react-native";

export default function HomeScreen() {
  return (
    <View className="flex-1 bg-black px-6 justify-center">
      <View className="rounded-2xl bg-zinc-900 p-6 border border-zinc-800">
        <Text className="text-2xl text-white font-bold">NativeWind працює ✅</Text>
        <Text className="mt-2 text-zinc-300">
          Стилі задаються через className як у TailwindCSS.
        </Text>

        <Pressable className="mt-5 rounded-xl bg-green-500 py-3 items-center">
          <Text className="text-black font-bold text-base">Кнопка</Text>
        </Pressable>
      </View>
    </View>
  );
}