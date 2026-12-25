import React,{useEffect,useState} from 'react';
import {View,Text,TextInput,Button,FlatList,Pressable,StyleSheet} from 'react-native';
import AsyncStorage from '@react-native-async-storage/async-storage';
export default function App(){
 const [items,setItems]=useState([]),[text,setText]=useState(''),[ready,setReady]=useState(false),[error,setError]=useState('');
 useEffect(()=>{AsyncStorage.getItem('tasks').then(value=>{if(value){const data=JSON.parse(value);if(!Array.isArray(data))throw Error();setItems(data);}}).catch(()=>setError('Не удалось загрузить список')).finally(()=>setReady(true));},[]);
 useEffect(()=>{if(ready)AsyncStorage.setItem('tasks',JSON.stringify(items)).catch(()=>setError('Не удалось сохранить список'));},[items,ready]);
 function add(){if(!text.trim())return;setItems([...items,{id:Date.now().toString()+Math.random(),text:text.trim(),done:false}]);setText('');}
 return <View style={styles.page}><Text style={styles.title}>Список дел</Text><TextInput style={styles.input} placeholder="Новое дело" value={text} onChangeText={setText}/><Button title="Добавить" disabled={!ready} onPress={add}/><Text>{error}</Text><FlatList data={items} keyExtractor={i=>i.id} renderItem={({item})=><View style={styles.row}><Pressable style={{flex:1}} onPress={()=>setItems(items.map(i=>i.id===item.id?{...i,done:!i.done}:i))}><Text style={{textDecorationLine:item.done?'line-through':'none'}}>{item.text}</Text></Pressable><Button title="Удалить" onPress={()=>setItems(items.filter(i=>i.id!==item.id))}/></View>}/></View>;
}
const styles=StyleSheet.create({page:{flex:1,padding:24,paddingTop:60,backgroundColor:'#fff'},title:{fontSize:24,marginBottom:15},input:{borderWidth:1,padding:10,marginBottom:10},row:{flexDirection:'row',alignItems:'center',gap:10,paddingVertical:8}});


//Что бы запустить нужен npm и команда
//npm run web