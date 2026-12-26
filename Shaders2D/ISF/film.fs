/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Stylize"
  ],
  "CREDIT": "FrameSpace",
  "DESCRIPTION": "Pearlescent thin-film interference on height A. Amount controls iridescent color independently of the shape. Scale changes optical thickness.",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
    {
      "NAME": "fsScale",
      "TYPE": "float",
      "MIN": 0.25,
      "MAX": 4,
      "DEFAULT": 1
    },
    {
      "NAME": "fsAmount",
      "TYPE": "float",
      "MIN": 0,
      "MAX": 1,
      "DEFAULT": 0.84
    },
    {
      "NAME": "fsRate",
      "TYPE": "float",
      "MIN": -2,
      "MAX": 2,
      "DEFAULT": 0.69
    },
    {
      "NAME": "fsAngle",
      "TYPE": "float",
      "MIN": -180,
      "MAX": 180,
      "DEFAULT": 0
    },
    {
      "NAME": "fsVariation",
      "TYPE": "float",
      "MIN": 0,
      "MAX": 9999,
      "DEFAULT": 71
    },
    {
      "NAME": "fsHeight",
      "TYPE": "float",
      "MIN": 0,
      "MAX": 3,
      "DEFAULT": 1
    },
    {
      "NAME": "fsShadow",
      "TYPE": "color",
      "DEFAULT": [
        0.03529,
        0.07451,
        0.18431,
        1
      ]
    },
    {
      "NAME": "fsMid",
      "TYPE": "color",
      "DEFAULT": [
        0.14118,
        0.27059,
        0.67451,
        1
      ]
    },
    {
      "NAME": "fsLight",
      "TYPE": "color",
      "DEFAULT": [
        1,
        0.45098,
        0.32549,
        1
      ]
    },
    {
      "NAME": "fsPaper",
      "TYPE": "color",
      "DEFAULT": [
        1,
        0.92941,
        0.8,
        1
      ]
    }
  ]
}*/
// FrameSpace • film • fragment pass
#define S fsScale
#define K fsAmount
#define T (TIME * fsRate)
#define seed (fsVariation * 0.0713)
#define depth fsHeight
#define c0 fsShadow.rgb
#define c1 fsMid.rgb
#define c2 fsLight.rgb
#define c3 fsPaper.rgb

float sat(float x){return clamp(x,0.,1.);}
float lum(vec3 c){return dot(c,vec3(.27,.59,.14));}
float energy(vec3 c){return max(c.r,max(c.g,c.b));}
float val(vec3 c){return .65*lum(c)+.35*energy(c);}
vec2 perp(vec2 v){return vec2(-v.y,v.x);}
vec2 dir(float a){return vec2(cos(a),sin(a));}
mat2 rot(float a){vec2 r=dir(a);return mat2(r,perp(r));}
vec2 unit(vec2 v){return v*inversesqrt(.000001+dot(v,v));}
float hash(vec2 z){
 vec3 w=fract(z.xyx*vec3(.1031,.103,.0973));
 w+=dot(w,w.yxz+33.33);return fract((w.x+w.y)*w.z);
}
vec2 rnd(vec2 p){return vec2(hash(p),hash(p+vec2(49.57,8.21)));}
float noise(vec2 p){
 vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
 return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);
}
float fbm(vec2 p){
 float f=0.;
 for(int j=0;j<5;j++){
  f+=noise(p)*exp2(-float(j+1));p=mat2(1.56,-1.37,1.37,1.56)*p+vec2(7.2,4.8);
 }
 return f;
}
vec2 tide(vec2 x,float t){
 vec2 z=x+vec2(.157*t,-.22*t);
 vec2 n=vec2(noise(z+.28*t),noise(z.yx+5.3))-.5;
 return n+.36*(vec2(noise(z*2.6+2.*n+2.),noise(z*3.17-1.5*n))-.5);
}
vec3 ramp(float u){
 u=sat(u);
 return mix(mix(c0,c1,smoothstep(.015,.425,u)),mix(c2,c3,smoothstep(.66,.99,u)),smoothstep(.33,.77,u));
}
vec3 A(vec2 v){return IMG_NORM_PIXEL(inputImage,clamp(vec2(v.x,1.0-v.y),0.0,1.0)).rgb;}
vec3 B(vec2 v){return vec3(0.0);}
float V(vec2 v){return val(A(v));}
vec2 surfaceSlope(vec2 v,vec2 pitch){
 vec2 dx=vec2(pitch.x,0.),dy=vec2(0.,pitch.y);
 return vec2(val(A(v+dx))-val(A(v-dx)),val(A(v+dy))-val(A(v-dy)));
}
vec3 diffuseInk(vec2 v,vec2 r){
 vec3 pigment=.2*A(v);
 for(int j=0;j<8;++j){
   float z=float(j);
   pigment+=.1*A(v+r*dir(2.4*z)*sqrt(.12+z*.11));
 }
 return pigment;
}
void main(){
 vec2 u=vec2(isf_FragNormCoord.x,1.-isf_FragNormCoord.y);
 vec2 px=1./RENDERSIZE, metric=vec2(RENDERSIZE.x/RENDERSIZE.y,1.);
 float ang=radians(fsAngle);
 vec2 p=rot(-ang)*((u-.5)*metric)/S;
 vec2 q=p+vec2(seed,seed*.719);
 vec3 a=A(u),b=B(u);
 float x=val(a),y=val(b);
 vec3 c=vec3(0.);
 
 float pitch=max(1.15*px.y,.0027*clamp(S,.55,2.));
 vec2 dh=surfaceSlope(u,vec2(pitch)/metric)*(.5/pitch);
 vec3 nn=normalize(vec3(-dh*(.062*depth),1.));
 vec3 refl=reflect(vec3(0.,0.,-1.),nn);
 float grazing=1.-nn.z;
 float live=smoothstep(.001,.078,x+.45*grazing);
 vec2 lamp=dir(ang+.28*sin(.39*T+.79*seed));
 vec2 studio=vec2(dot(lamp,refl.xy),dot(perp(lamp),refl.xy));
 vec2 pos=(u-.5)*metric;

 // Thin dielectric film. Optical path is twice the thickness multiplied
 // by the index and the cosine of the angle inside the coating.
 float h=sat(x);
 float thick=(166.+372.*h+71.*sin(3.7*p.x-3.1*p.y+.26*T+seed)+
              48.*sin(8.6*p.y+2.5*h-.31*T))*(.76+.24*min(S,2.5));
 float ct=sqrt(1.-(1.-nn.z*nn.z)/(1.365*1.365));
 float path=2.*1.365*thick*ct;
 vec3 phase=(6.283185*path)/vec3(635.,532.,451.);
 // A finite wavelength interval mutes high orders of interference.
 vec3 wave=.5-.5*cos(phase)*exp(-.13*fwidth(phase)-.00172*phase*phase);
 vec3 chroma=wave-lum(wave);
 float z=studio.y-.33*refl.z+.28*studio.x+.36*dot(pos,lamp)+.08*sin(.28*T+seed);
 float cover=smoothstep(-.66,-.12,z)*(1.-smoothstep(-.1,.18,z));
 float pearl=.28+.39*h+.17*studio.x+.21*cover+.058*sin(3.4*studio.y+T*.26);
 vec3 nacre=vec3(pearl)+.69*K*chroma;
 float stripe=exp(-17.*abs(.11+z));
 float glint=exp(-33.*abs(.68+studio.x-.21*studio.y-.11*refl.z));
 vec3 soft=mix(vec3(1.),c3,.33);
 vec3 sheen=nacre*(.84+.11*h)+soft*(.32*stripe+.24*grazing+.27*glint);
 c=mix(c0*.12,sheen,live);
 gl_FragColor=vec4(clamp(c,0.,4.),1.);
}
