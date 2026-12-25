import React,{useEffect} from 'react';
import {View,Text,Button,Pressable,StyleSheet} from 'react-native';
import {createStore} from 'redux';
import {Provider,useDispatch,useSelector} from 'react-redux';
const initial={score:0,misses:0,playing:false,animal:null};
function reducer(state=initial,action){
 if(action.type==='start')return {...initial,playing:true};
 if(!state.playing)return state;
 if(action.type==='next'){const misses=state.misses+(state.animal&&state.animal.kind!=='🐼'?1:0);return {...state,misses,playing:misses<=4,animal:action.animal};}
 if(action.type==='hit'){if(!state.animal||state.animal.id!==action.id)return state;return {...state,score:state.score+(state.animal.kind==='🐼'?0:1),playing:state.animal.kind!=='🐼',animal:null};}
 if(action.type==='miss'){const misses=state.misses+1;return {...state,misses,playing:misses<=4};}
 return state;
}
const store=createStore(reducer);
function Game(){const state=useSelector(s=>s),dispatch=useDispatch();
 useEffect(()=>{if(!state.playing)return;let id=0;function next(){const kinds=['🐱','🐰','🦊','🐼'];dispatch({type:'next',animal:{id:++id,kind:kinds[Math.floor(Math.random()*4)],x:Math.floor(Math.random()*4),y:Math.floor(Math.random()*4)}});}next();const timer=setInterval(next,1300);return ()=>clearInterval(timer);},[state.playing]);
 return <View style={styles.page}><Text style={styles.title}>Не трогай панду</Text><Text>Очки: {state.score}. Промахи: {state.misses}/4</Text><Text>Нажимай на животных. Панду пропускай. Пятый промах завершает игру.</Text><View style={styles.board}>{Array.from({length:16},(_,i)=><Pressable key={i} style={styles.cell} onPress={()=>dispatch(state.animal&&state.animal.x===i%4&&state.animal.y===Math.floor(i/4)?{type:'hit',id:state.animal.id}:{type:'miss'})}><Text style={{fontSize:34}}>{state.playing&&state.animal&&state.animal.x===i%4&&state.animal.y===Math.floor(i/4)?state.animal.kind:''}</Text></Pressable>)}</View><Text>{state.playing?'Игра идёт':'Игра остановлена'}</Text><Button title="Начать заново" onPress={()=>dispatch({type:'start'})}/></View>;
}
export default function App(){return <Provider store={store}><Game/></Provider>;}
const styles=StyleSheet.create({page:{flex:1,padding:24,paddingTop:60,gap:15,backgroundColor:'#fff'},title:{fontSize:24},board:{width:280,height:280,flexDirection:'row',flexWrap:'wrap'},cell:{width:70,height:70,borderWidth:1,alignItems:'center',justifyContent:'center'}});

//Что бы запустить нужен npm и команда
//npm run web