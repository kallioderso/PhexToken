# PhexToken
this project is a **BPE** Package for **C#**, containing multiple different *forms* of the Byte Pair Encoding - Tokenizer Prinipce. usefull for the creation or preparation of an Neuronal Network training for Artificial Intelligence Purposes

---

## Structure
- [BPE Clases](#bpe-clases)
  - [BPE](#bpe)
  - [BpeConsole](#bpeconsole)
  - [BpeFile](#bpefile)
- [Concept](#concept)
- [Function](#function)
  - [Training](#training)
  - [MergeOrder](#mergeorder)
  - [Vocabulary](#vocabulary)
- [Author](#Author)

---

## BPE Clases


### Overview
- **BPE**: just a normal BPE Class
- **BpeConsole**: a child class of BPE, with focus on Console Outputs
- **BpeFile**: a child clas of BPE, with focus on File Outputs


### BPE
- ***Objects***

    making use of the general BPE concept to provide a class, which objects can be created with empty Constructor for Training Purposes or with FilePath in Constructor as Parameter to load pretrained BPEs. 


- ***Training***

    For Trainingpurposes there is a **Train** method taking both a List of strings as Trainingdata and a Token amount maximum to prevent your Vocabulary from grwoing to bigh to be usefull or ending up with unsatisfying numbers like *192314* for example.


- **Encoding**

    To Encode your Text into the Vocabulary IDs, you can use the **Encode** method taking a List of strings as Parameter. this Lists contents are than transformed into Tokens via the pretrained **Mergerules** (sideresult of the Training process). This method than returns a list of vocabulary IDs


- **Decoding**

    To Decode your Text into readble Texts, you can use the **Decode** method taking a List of Ids as Parameter. this lists contents are than transformed into readable Text via lokking the IDs up in the **IDtoToken** Dictionary (main goal of the Training process). The results are than returned by the method as list of strings.

### BpeConsole

- ***General***
    
    as children of [BPE](#bpe) this class contains every base Method of it and standsout only by its way of handling *Encoding* **/** *Decoding*. The Focus here is placed around Outputing the results directly into the Console.


- ***Objects***

    this Classes objects are created the same way [BPE](#bpe) objects are created, with both options:
  - *empty Constructor*
  - *Constructor with FilePath parameter*


- **Encoding**

    To Encode there is a **Encode** method taking a List of Strings as Parameter and than splits it up into Tokens which than are combined with different special characters to mark: 
  - **unfinished words**: words consisting of multiple tokens (shown by a '**+**' between them)
  - **finished words**: words ending and therefore a next word following (shown by a '**-**' between them)

  This Methods result is than outputed via the **Console.Writeline** Method


  - **Decoding**

      To Decode there is a **Decode** method taking a List of Strings as Paramter and than splits them according to the special characters ('**+**' & '**-**') to identify word endings and unfinished words, consisting of multiple IDs. After that the entire list of IDs is put into the **IDtoToken** Dictionary, giving back the Tokens which then are combined according to the special characters from above.
  
    This Methods result is than outputed via the **Console.Writeline** Method

### BpeFile

- ***General***

  as children of [BPE](#bpe) this class contains every base Method of it and standsout only by its way of handling *Encoding* **/** *Decoding*. The Focus here is placed around Outputing / Saving the results directly into Files given by Parameters for their path


- ***Objects***

  this Classes objects are created the same way [BPE](#bpe) objects are created, with both options:
    - *empty Constructor*
    - *Constructor with FilePath parameter*


- **Encoding**
  
    To Encode there is a **Encode** method taking a List of Strings as Parameter and than splits it up into Tokens which than are combined with different special characters to mark:
    - **unfinished words**: words consisting of multiple tokens (shown by a '**+**' between them)
    - **finished words**: words ending and therefore a next word following (shown by a '**-**' between them)
    
    This Methods result is than outputed via the given **Filepath** parameter, into the resulting FilePath as *.txt* file


- **Decoding**

  To Decode there is a **Decode** method taking a List of Strings as Paramter and than splits them according to the special characters ('**+**' & '**-**') to identify word endings and unfinished words, consisting of multiple IDs. After that the entire list of IDs is put into the **IDtoToken** Dictionary, giving back the Tokens which then are combined according to the special characters from above.
  
    This Methods result is than outputed via the given **Filepath** parameter, into the resulting FilePath as *.txt* file

---

## Concept

By itself the Concept of **BPE** is nothing to special or hard to understand, imagine the following:

- you have the following text of training Data:
    ~~~
    He had had his dads Number
    ~~~
- This text will then be splited up into multiple strings according to the spaces in between them. strings occuring multiple times are written out just ones and marked with the multiplier they occur with:
    ~~~
  He
  ~~~
  ~~~
  2x had
  ~~~
  ~~~
  his
  ~~~
  ~~~
  dads
  ~~~
  ~~~
  Number
  ~~~

- after this step we will now need to split each string into the chars they consist of, but still keep the number of times the string is occuring in the Trainingstext

  ~~~
     H | e
  ~~~
  ~~~
  2x h | a | d
  ~~~
  ~~~ 
     h | i | s
  ~~~
  ~~~ 
     d | a | d | s
  ~~~
  ~~~ 
     N | u | m | b | e | r
  ~~~
  
- Now comes the fun part, we need to take all possible Token Combination (yes, our indiviual chars are at this point already individual Tokens) and take down their number of occuring. For examples occurs the combination: ***"ad"*** both in *dads* and *had*
  ~~~
  2x h | ad
  ~~~
  ~~~
     d | ad | s
  ~~~
  
- as the multiplier in had is still functioning the combination **ad** occurs in total 3 times and is therefore the most occuring token combination amoung the given trainingdata.
- a new mergerule gets added in the following form: 
  ~~~
  (a + d = ad)
  ~~~
- this new Mergerule is than be used on each of the words from before to combine them, therefore 
  ~~~
  h | a | d
  ~~~
- becomes in the general context
  ~~~ 
  h | ad
  ~~~
  
- continuing this process among the entirety of the text until we reach the max Vocabulary size or no more possible combinations and create a tokenizer mergerule and vocabulary IDs.

---

## Function

to let this concepts come to life i tried to understand them as good as possible, therefore i watched a lot of different Youtube videos and let a Ai explain to me how the things i dont get Work, important for this is, that i still coded anything myself, i just got to know how everything worked without allowing the Ai to output Code or change my Files in any ways

### Training

- the training of the [BPE-Clases](#bpe-clases) is performed via the general [Concept](#concept) of BPE eventhough i added the [MergeOrder](#mergeorder) and [Vocabulary](#vocabulary) as seperatly Clases to improve the visibility of the project and its structure
- Important for a Efficient training is as it seemed to loke like during all of my testing, which **Sort Concept** you are yousing. For example here are the advanatages and deadvantages of some of theme:
  - **BubbleSort**: one of the most basic Sort algorithm by putting to values into a 'Bubble' and moving them according to higher or lower values. it isnt that fas but almost keeps it speed even with heavier trainingsets
  - **QuickSort**: iterative way of sorting elements in a Array or List, therefore Fast but Expensive in therms of RAM, especially when you have thousands of different words in your Training Vocabulary
- eventhough this allows for adjustens according to the aimed Trainingset i kept it with the **Aggregate** Method as it seems to be a good middle way. 
- i would not suggest using the basic **OrderByDescend** method as it was much slower for me and therefore slowed down my Training Processes using this Method

### MergeOrder

- The MergeOrder in general represents the Order in which the Tokenizer learns and later as well Tokenizes Texts.
- The [MergeOrder class](MergeOrder.cs) provides both a way to **Load** and **Save** the **MergeOrder** in files which is especially usefull considering that your Training commonly aimes on using this exact MergeOrder in a later Trainingstate.
- MergeOrders are here stored without the basic Chars, to prevent Crashes when the Program tries to make out of **'**Nothing**' + '**Nothing**'** some sort of **'**char**'**
- besides that MergeOrders are stored in the following format:
~~~
Part_A;Part_B;Result
~~~
- but to be more exactly is this not completly true, as the **Parts** and the **Result** are represented in form of their [Voabulary](#vocabulary) *ID* instead of the *Token*

### Vocabulary

- The Vocabulary in general represents all the Tokens your **Tokenizer** knows exist and how to build them out of other *Tokens*
- The [Vocabulary class](Vocabulary.cs) provides both a way to *+Load** and **Save** the **Vocabulary** and is necessary for the **MergeOrder** to **Load**.
- Even the Basic Chars become part of the Vocabulary at the beginning of each training phase. by that, [BPE](#bpe) is able to not only learn **English** Tokens, but as well **French**, **Russian** or other languages relying on special letters or symbols
- Vocabular is stored in the following way:
~~~
ID = Token
~~~
- for example:
~~~
1241 = Welcome
~~~

---

## Author

- I am Pascal Lösch and the Author of this Project / repository.
- Currently i am attempting my A-levels at the Staatliche Berufsbildende Schule Sonneberg, briefly SBBS, in Germany.
- In my School there are STEM activitys. By them i got inspirated to create even more Projects as before and especially this Project
- by this proejct and a soonly following project for the entirety of a Neuronal Network with **EmbeddingLayers**, **Matrix** and **DenseLayers** i hope to create something beautiful both for myself, my career and our schools cute robots of the type NAO6 from Softbank Robotics

