import React, {useState} from 'react';
import {View,Text,Button,StyleSheet} from 'react-native';
export default function App(){const [count,setCount]=useState(0);return <View style={styles.page}><Text style={styles.title}>Первое приложение</Text><Text>Нажатий: {count}</Text><Button title="Нажать" onPress={()=>setCount(count+1)}/><Button title="Сброс" onPress={()=>setCount(0)}/></View>;}
const styles=StyleSheet.create({page:{flex:1,padding:30,paddingTop:70,gap:16,backgroundColor:'#fff'},title:{fontSize:24}});
